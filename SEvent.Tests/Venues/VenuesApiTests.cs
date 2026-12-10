using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Venues;

/// <summary>Tiêu chí chấp nhận của FR-AD-05 và BR-40, BR-41.</summary>
public class VenuesApiTests : IClassFixture<VenuesApiFactory>
{
    private readonly VenuesApiFactory _factory;
    private readonly HttpClient _admin;

    public VenuesApiTests(VenuesApiFactory factory)
    {
        _factory = factory;
        _admin = Client(Role.Admin);
    }

    [Fact]
    public async Task Update_ReduceBelowUpcomingSessionCapacity_Returns409()
    {
        var venue = await AddVenueAsync(Unique("Hội trường A"), 300);
        await AddSessionAsync(venue.Id, EventStatus.Published, capacity: 200, startIn: TimeSpan.FromDays(5));

        var response = await _admin.PutAsJsonAsync($"/api/venues/{venue.Id}", Body(venue.Name, 150));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.True((await ReadJsonAsync(response)).GetProperty("errors").TryGetProperty("capacity", out _));
    }

    [Fact]
    public async Task Update_ReduceBelowOngoingSessionCapacity_Returns409()
    {
        var venue = await AddVenueAsync(Unique("Hội trường D"), 300);
        // Phiên dài 1 giờ, bắt đầu 30 phút trước: đang diễn ra
        await AddSessionAsync(venue.Id, EventStatus.Published, capacity: 200, startIn: TimeSpan.FromMinutes(-30));

        var response = await _admin.PutAsJsonAsync($"/api/venues/{venue.Id}", Body(venue.Name, 150));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReduceBelowSessionEndingExactlyNow_Succeeds()
    {
        var venue = await AddVenueAsync(Unique("Hội trường E"), 300);
        // Phiên dài 1 giờ, bắt đầu đúng 1 giờ trước: EndAt == now, đã kết thúc (khoảng [startAt, endAt))
        await AddSessionAsync(venue.Id, EventStatus.Published, capacity: 200, startIn: TimeSpan.FromHours(-1));

        var response = await _admin.PutAsJsonAsync($"/api/venues/{venue.Id}", Body(venue.Name, 150));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReduceButStillFitsUpcomingSessions_Succeeds()
    {
        var venue = await AddVenueAsync(Unique("Hội trường B"), 300);
        await AddSessionAsync(venue.Id, EventStatus.Published, capacity: 200, startIn: TimeSpan.FromDays(5));

        var response = await _admin.PutAsJsonAsync($"/api/venues/{venue.Id}", Body(venue.Name, 200));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(200, (await ReadJsonAsync(response)).GetProperty("capacity").GetInt32());
    }

    [Fact]
    public async Task Update_ReduceBelowPastOrCancelledSessions_Succeeds()
    {
        var venue = await AddVenueAsync(Unique("Hội trường C"), 300);
        await AddSessionAsync(venue.Id, EventStatus.Completed, capacity: 250, startIn: TimeSpan.FromDays(-5));
        await AddSessionAsync(venue.Id, EventStatus.Cancelled, capacity: 250, startIn: TimeSpan.FromDays(5));

        var response = await _admin.PutAsJsonAsync($"/api/venues/{venue.Id}", Body(venue.Name, 100));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Create_CapacityBelowOne_Returns400(int capacity)
    {
        var response = await _admin.PostAsJsonAsync("/api/venues", Body(Unique("Phòng"), capacity));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.Equal("VALIDATION_FAILED", body.GetProperty("code").GetString());
        Assert.True(body.GetProperty("errors").TryGetProperty("capacity", out _));
    }

    [Fact]
    public async Task Create_MissingAddress_Returns400()
    {
        var response = await _admin.PostAsJsonAsync("/api/venues", new { name = Unique("Phòng"), capacity = 10 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ReadJsonAsync(response)).GetProperty("errors").TryGetProperty("address", out _));
    }

    [Fact]
    public async Task Create_Valid_Returns201WithLocation()
    {
        var name = Unique("Phòng họp");

        var response = await _admin.PostAsJsonAsync("/api/venues", Body($" {name} ", 40));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.Equal(name, body.GetProperty("name").GetString());
        var get = await _admin.GetAsync(response.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
    }

    [Fact]
    public async Task Create_NameDiffersOnlyByCase_Returns409()
    {
        var venue = await AddVenueAsync(Unique("Sảnh"), 50);

        var response = await _admin.PostAsJsonAsync("/api/venues", Body(venue.Name.ToUpperInvariant(), 50));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Create_Organiser_Returns403()
    {
        var response = await Client(Role.Organiser).PostAsJsonAsync("/api/venues", Body(Unique("Phòng"), 10));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task List_Participant_Returns403()
    {
        var response = await Client(Role.Participant).GetAsync("/api/venues");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task List_SearchAndMinCapacity_FiltersAndSortsByCapacityDesc()
    {
        var tag = Guid.NewGuid().ToString("N")[..8];
        var small = await AddVenueAsync($"Phòng {tag} nhỏ", 20);
        var big = await AddVenueAsync($"Phòng {tag} lớn", 500);
        var mid = await AddVenueAsync(Unique("Hội trường"), 100, address: $"Tầng {tag}");
        await AddVenueAsync($"Phòng {tag} đã xóa", 999, isDeleted: true);

        var response = await Client(Role.Organiser).GetAsync($"/api/venues?q={tag}&minCapacity=50&sort=-capacity");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await ReadJsonAsync(response);
        var ids = body.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("id").GetInt32()).ToList();
        Assert.Equal([big.Id, mid.Id], ids);
        Assert.DoesNotContain(small.Id, ids);
        Assert.Equal(2, body.GetProperty("totalCount").GetInt32());
    }

    [Fact]
    public async Task List_UnknownSortField_Returns400()
    {
        var response = await _admin.GetAsync("/api/venues?sort=address");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_Deleted_Returns404()
    {
        var venue = await AddVenueAsync(Unique("Cũ"), 10, isDeleted: true);

        var response = await _admin.GetAsync($"/api/venues/{venue.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_UsedByPublishedEvent_Returns409()
    {
        var venue = await AddVenueAsync(Unique("Đang dùng"), 100);
        await AddSessionAsync(venue.Id, EventStatus.Published, capacity: 50, startIn: TimeSpan.FromDays(3));

        var response = await _admin.DeleteAsync($"/api/venues/{venue.Id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("Địa điểm đang được sử dụng.", (await ReadJsonAsync(response)).GetProperty("title").GetString());
    }

    [Fact]
    public async Task Delete_OnlyCompletedEvents_SoftDeletesAndKeepsSessionVenue()
    {
        var venue = await AddVenueAsync(Unique("Đã xong"), 100);
        var sessionId = await AddSessionAsync(venue.Id, EventStatus.Completed, capacity: 50, startIn: TimeSpan.FromDays(-3));

        var response = await _admin.DeleteAsync($"/api/venues/{venue.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _admin.GetAsync($"/api/venues/{venue.Id}")).StatusCode);
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var session = await db.Sessions.AsNoTracking().Include(s => s.Venue).SingleAsync(s => s.Id == sessionId);
        Assert.True(session.Venue.IsDeleted);
        Assert.Equal(venue.Name, session.Venue.Name);
    }

    private static string Unique(string prefix) => $"{prefix} {Guid.NewGuid():N}";

    private static object Body(string name, int capacity) => new { name, address = "1 Đại Cồ Việt, Hà Nội", capacity };

    private HttpClient Client(Role role)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(1, role.ToString()));
        return client;
    }

    private async Task<Venue> AddVenueAsync(string name, int capacity, string address = "Hà Nội", bool isDeleted = false)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var venue = new Venue { Name = name, Address = address, Capacity = capacity, IsDeleted = isDeleted };
        db.Venues.Add(venue);
        await db.SaveChangesAsync();
        return venue;
    }

    private async Task<int> AddSessionAsync(int venueId, EventStatus status, int capacity, TimeSpan startIn)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var start = _factory.Clock.Now + startIn;
        var ev = new Event
        {
            Name = "Sự kiện thử",
            Category = new Category { Name = Unique("Loại") },
            OrganiserId = 1,
            StartAt = start,
            EndAt = start.AddHours(2),
            RegistrationDeadline = start.AddDays(-1),
            Status = status,
        };
        var session = new Session { Title = "Phiên 1", VenueId = venueId, StartAt = start, EndAt = start.AddHours(1), Capacity = capacity };
        ev.Sessions.Add(session);
        db.Events.Add(ev);
        await db.SaveChangesAsync();
        return session.Id;
    }

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response) =>
        JsonElement.Parse(await response.Content.ReadAsStringAsync());
}
