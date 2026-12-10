using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Categories;

/// <summary>Tiêu chí chấp nhận của FR-AD-04 và BR-40, BR-41.</summary>
public class CategoriesApiTests : IClassFixture<InMemoryApiFactory>
{
    private readonly InMemoryApiFactory _factory;
    private readonly HttpClient _admin;

    public CategoriesApiTests(InMemoryApiFactory factory)
    {
        _factory = factory;
        _admin = Client(Role.Admin);
    }

    [Fact]
    public async Task Create_NameDiffersOnlyByCase_Returns409()
    {
        var name = Unique("Workshop");
        Assert.Equal(HttpStatusCode.Created, (await _admin.PostAsJsonAsync("/api/categories", new { name })).StatusCode);

        var response = await _admin.PostAsJsonAsync("/api/categories", new { name = name.ToUpperInvariant() });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.Equal("CONFLICT", body.GetProperty("code").GetString());
        Assert.True(body.GetProperty("errors").TryGetProperty("name", out _));
    }

    [Fact]
    public async Task Create_Valid_Returns201WithTrimmedNameAndZeroEvents()
    {
        var name = Unique("Hội thảo");

        var response = await _admin.PostAsJsonAsync("/api/categories", new { name = $"  {name}  ", description = "Chia sẻ chuyên môn" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var body = await ReadJsonAsync(response);
        Assert.Equal(name, body.GetProperty("name").GetString());
        Assert.Equal("Chia sẻ chuyên môn", body.GetProperty("description").GetString());
        Assert.Equal(0, body.GetProperty("eventCount").GetInt32());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_BlankName_Returns400(string name)
    {
        var response = await _admin.PostAsJsonAsync("/api/categories", new { name });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ReadJsonAsync(response)).GetProperty("errors").TryGetProperty("name", out _));
    }

    [Fact]
    public async Task Create_NameOver100Chars_Returns400()
    {
        var response = await _admin.PostAsJsonAsync("/api/categories", new { name = new string('a', 101) });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData(Role.Organiser)]
    [InlineData(Role.Participant)]
    public async Task Create_NotAdmin_Returns403(Role role)
    {
        var response = await Client(role).PostAsJsonAsync("/api/categories", new { name = Unique("Khác") });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task List_Anonymous_SortedByNameWithEventCount()
    {
        var b = await AddCategoryAsync(Unique("Bbb"));
        var a = await AddCategoryAsync(Unique("Aaa"));
        await AddEventAsync(b.Id, EventStatus.Published);
        await AddEventAsync(b.Id, EventStatus.Completed);
        // BR-15: sự kiện chưa công khai hoặc đã hủy không được đếm
        await AddEventAsync(b.Id, EventStatus.Draft);
        await AddEventAsync(b.Id, EventStatus.Cancelled);

        var items = await ListAsync(_factory.CreateClient());

        var ids = items.Select(i => i.GetProperty("id").GetInt32()).ToList();
        Assert.True(ids.IndexOf(a.Id) < ids.IndexOf(b.Id));
        Assert.Equal(2, items.Single(i => i.GetProperty("id").GetInt32() == b.Id).GetProperty("eventCount").GetInt32());
    }

    [Fact]
    public async Task Update_RenameToOwnNameDifferentCase_Succeeds()
    {
        var category = await AddCategoryAsync(Unique("Seminar"));

        var response = await _admin.PutAsJsonAsync($"/api/categories/{category.Id}", new { name = category.Name.ToUpperInvariant() });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(category.Name.ToUpperInvariant(), (await ReadJsonAsync(response)).GetProperty("name").GetString());
    }

    [Fact]
    public async Task Update_NameOfAnotherCategory_Returns409()
    {
        var existing = await AddCategoryAsync(Unique("Talkshow"));
        var other = await AddCategoryAsync(Unique("Meetup"));

        var response = await _admin.PutAsJsonAsync($"/api/categories/{other.Id}", new { name = existing.Name });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Update_DeletedCategory_Returns404()
    {
        var category = await AddCategoryAsync(Unique("Cũ"), isDeleted: true);

        var response = await _admin.PutAsJsonAsync($"/api/categories/{category.Id}", new { name = Unique("Mới") });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_UsedByPublishedEvent_Returns409()
    {
        var category = await AddCategoryAsync(Unique("Đang dùng"));
        await AddEventAsync(category.Id, EventStatus.Published);

        var response = await _admin.DeleteAsync($"/api/categories/{category.Id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("Loại đang được sử dụng.", (await ReadJsonAsync(response)).GetProperty("title").GetString());
    }

    [Fact]
    public async Task Delete_OnlyCompletedOrCancelledEvents_SoftDeletesAndHidesFromList()
    {
        var category = await AddCategoryAsync(Unique("Đã xong"));
        var eventId = await AddEventAsync(category.Id, EventStatus.Completed);
        await AddEventAsync(category.Id, EventStatus.Cancelled);

        var response = await _admin.DeleteAsync($"/api/categories/{category.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.DoesNotContain(await ListAsync(_admin), i => i.GetProperty("id").GetInt32() == category.Id);

        // BR-41: bản ghi vẫn còn, sự kiện cũ vẫn trỏ đúng loại và tên
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var stored = await db.Events.AsNoTracking().Include(e => e.Category).SingleAsync(e => e.Id == eventId);
        Assert.True(stored.Category.IsDeleted);
        Assert.Equal(category.Name, stored.Category.Name);
    }

    [Fact]
    public async Task Create_SameNameAsDeletedCategory_Succeeds()
    {
        var deleted = await AddCategoryAsync(Unique("Tái dùng"), isDeleted: true);

        var response = await _admin.PostAsJsonAsync("/api/categories", new { name = deleted.Name });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Delete_Missing_Returns404()
    {
        var response = await _admin.DeleteAsync("/api/categories/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static string Unique(string prefix) => $"{prefix} {Guid.NewGuid():N}";

    private HttpClient Client(Role role)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(1, role.ToString()));
        return client;
    }

    private async Task<Category> AddCategoryAsync(string name, bool isDeleted = false)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var category = new Category { Name = name, IsDeleted = isDeleted };
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        return category;
    }

    private async Task<int> AddEventAsync(int categoryId, EventStatus status)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var start = DateTimeOffset.UtcNow.AddDays(10);
        var ev = new Event
        {
            Name = "Sự kiện thử",
            CategoryId = categoryId,
            OrganiserId = 1,
            StartAt = start,
            EndAt = start.AddHours(2),
            RegistrationDeadline = start.AddDays(-1),
            Status = status,
        };
        db.Events.Add(ev);
        await db.SaveChangesAsync();
        return ev.Id;
    }

    private static async Task<List<JsonElement>> ListAsync(HttpClient client)
    {
        var response = await client.GetAsync("/api/categories");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await ReadJsonAsync(response)).EnumerateArray()];
    }

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response) =>
        JsonElement.Parse(await response.Content.ReadAsStringAsync());
}
