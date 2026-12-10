using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Middleware;

public class ProblemDetailsTests(ProbeApiFactory factory) : IClassFixture<ProbeApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task AppException_ScheduleConflict_Returns409WithCodeAndFieldErrors()
    {
        var response = await _client.GetAsync("/api/test-probe/app-exception");

        var body = await ReadProblemAsync(response, HttpStatusCode.Conflict);
        Assert.Equal("SCHEDULE_CONFLICT", body.GetProperty("code").GetString());
        Assert.Equal("Phiên bị trùng giờ.", body.GetProperty("title").GetString());
        Assert.Equal("Trùng giờ với phiên khác.", body.GetProperty("errors").GetProperty("startAt")[0].GetString());
        Assert.False(string.IsNullOrEmpty(body.GetProperty("traceId").GetString()));
    }

    [Fact]
    public async Task AppException_WithExtra_AddsExtraFields()
    {
        var response = await _client.GetAsync("/api/test-probe/app-exception-extra");

        var body = await ReadProblemAsync(response, HttpStatusCode.BadRequest);
        Assert.Equal("XML_INVALID", body.GetProperty("code").GetString());
        Assert.Equal("Schema", body.GetProperty("stage").GetString());
    }

    [Fact]
    public async Task UnhandledException_Any_Returns500WithoutTechnicalDetails()
    {
        var response = await _client.GetAsync("/api/test-probe/unhandled");

        var raw = await response.Content.ReadAsStringAsync();
        var body = await ReadProblemAsync(response, HttpStatusCode.InternalServerError);
        Assert.Equal("INTERNAL_ERROR", body.GetProperty("code").GetString());
        Assert.DoesNotContain("secret-table-name", raw, StringComparison.Ordinal);
        Assert.DoesNotContain("InvalidOperationException", raw, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Validation_MissingAndOutOfRange_Returns400WithCamelCaseVietnameseErrors()
    {
        var response = await _client.PostAsJsonAsync("/api/test-probe/echo", new { capacity = 500 });

        var body = await ReadProblemAsync(response, HttpStatusCode.BadRequest);
        Assert.Equal("VALIDATION_FAILED", body.GetProperty("code").GetString());
        var errors = body.GetProperty("errors");
        Assert.Equal("Họ tên là bắt buộc.", errors.GetProperty("fullName")[0].GetString());
        Assert.Equal("Sức chứa từ 1 đến 100.", errors.GetProperty("capacity")[0].GetString());
    }

    [Fact]
    public async Task Validation_DateWithoutOffset_Returns400()
    {
        var response = await PostJsonAsync("""{"fullName":"An","startAt":"2026-12-20T08:30:00"}""");

        var body = await ReadProblemAsync(response, HttpStatusCode.BadRequest);
        Assert.True(body.GetProperty("errors").TryGetProperty("startAt", out _));
    }

    [Fact]
    public async Task Json_DateWithVietnamOffset_ReturnsUtcAndEnumAsString()
    {
        var response = await PostJsonAsync("""{"fullName":"An","startAt":"2026-12-20T08:30:00+07:00"}""");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("2026-12-20T01:30:00+00:00", doc.RootElement.GetProperty("startAt").GetString());
    }

    [Fact]
    public async Task Auth_NoToken_Returns401Unauthorized()
    {
        var response = await _client.GetAsync("/api/test-probe/authorized");

        var body = await ReadProblemAsync(response, HttpStatusCode.Unauthorized);
        Assert.Equal("UNAUTHORIZED", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Auth_ValidToken_CurrentUserReadsSubject()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/test-probe/authorized");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(42, "Participant"));

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("42", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Auth_WrongRole_Returns403Forbidden()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/test-probe/admin");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(1, "Participant"));

        var response = await _client.SendAsync(request);

        var body = await ReadProblemAsync(response, HttpStatusCode.Forbidden);
        Assert.Equal("FORBIDDEN", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Routing_UnknownEndpoint_Returns404NotFound()
    {
        var response = await _client.GetAsync("/api/does-not-exist");

        var body = await ReadProblemAsync(response, HttpStatusCode.NotFound);
        Assert.Equal("NOT_FOUND", body.GetProperty("code").GetString());
    }

    [Theory]
    [InlineData("pageSize=101")]
    [InlineData("pageSize=0")]
    [InlineData("page=0")]
    public async Task Paging_OutOfRange_Returns400(string query)
    {
        var response = await _client.GetAsync($"/api/test-probe/paged?{query}");

        await ReadProblemAsync(response, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Paging_NoQuery_UsesDefaults()
    {
        var result = await _client.GetFromJsonAsync<JsonElement>("/api/test-probe/paged");

        Assert.Equal(1, result.GetProperty("page").GetInt32());
        Assert.Equal(10, result.GetProperty("pageSize").GetInt32());
    }

    private async Task<HttpResponseMessage> PostJsonAsync(string json)
    {
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        return await _client.PostAsync("/api/test-probe/echo", content);
    }

    private static async Task<JsonElement> ReadProblemAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return doc.RootElement.Clone();
    }
}
