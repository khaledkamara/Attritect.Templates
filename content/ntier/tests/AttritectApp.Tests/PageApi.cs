using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace AttritectApp.Tests;

/// <summary>
/// One page's API as one signed-in client, so a test is a few lines. Get one from <c>factory.Page("courses")</c>
/// (tenant projects: <c>factory.Page("courses", tenantId: 2)</c>). Every method checks the status it expects.
/// <code>
/// var courses = factory.Page("courses");
/// var id = await courses.CreateAsync(new { title = "Web" });            // 201, returns the id
/// await courses.ExpectInvalidAsync(new { title = "" }, "title");        // 400 naming the field
/// await courses.ExpectAsync(HttpStatusCode.Conflict, HttpMethod.Delete, id);
/// await courses.UpdateAsync(id, new { title = "Web 2" });               // 200
/// var row = await courses.GetAsync(id);  var rows = await courses.ListAsync("f.title=web&amp;sort=title:asc");
/// await courses.DeleteAsync(id);
/// await PageApi.AssertIsolatedAsync(owner, other, new { title = "Secret" });   // other can't see, change or delete it
/// </code>
/// </summary>
public sealed class PageApi(HttpClient client, string page)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;
    private string Url(int? id = null, string? query = null) =>
        $"/api/crud/{page}{(id is null ? "" : "/" + id)}{(string.IsNullOrEmpty(query) ? "" : "?" + query)}";

    /// <summary>Sends a request and checks the status. Returns the JSON body (default for an empty body).</summary>
    public async Task<JsonElement> ExpectAsync(HttpStatusCode status, HttpMethod method, int? id = null, object? body = null, string? query = null)
    {
        using var request = new HttpRequestMessage(method, Url(id, query));
        if (body is not null) request.Content = JsonContent.Create(body);
        using var response = await client.SendAsync(request, Ct);
        var text = await response.Content.ReadAsStringAsync(Ct);
        Assert.True(response.StatusCode == status, $"{method} {request.RequestUri} gave {(int)response.StatusCode}, expected {(int)status}: {text}");
        return text.Length > 0 ? JsonDocument.Parse(text).RootElement.Clone() : default;
    }

    public async Task<int> CreateAsync(object body) =>
        (await ExpectAsync(HttpStatusCode.Created, HttpMethod.Post, body: body)).GetProperty("id").GetInt32();

    public Task<JsonElement> GetAsync(int id) => ExpectAsync(HttpStatusCode.OK, HttpMethod.Get, id);

    public async Task<JsonElement[]> ListAsync(string? query = null) =>
        [.. (await ExpectAsync(HttpStatusCode.OK, HttpMethod.Get, query: query)).GetProperty("items").EnumerateArray()];

    public Task UpdateAsync(int id, object body) => ExpectAsync(HttpStatusCode.OK, HttpMethod.Put, id, body);

    public async Task DeleteAsync(int id)
    {
        using var response = await client.DeleteAsync(Url(id), Ct);
        Assert.True(response.IsSuccessStatusCode, $"DELETE {Url(id)} gave {(int)response.StatusCode}");
    }

    /// <summary>A create that must be refused with 400, naming <paramref name="field"/> (a camelCase property name).</summary>
    public async Task ExpectInvalidAsync(object body, string field)
    {
        var json = await ExpectAsync(HttpStatusCode.BadRequest, HttpMethod.Post, body: body);
        Assert.True(json.GetProperty("errors").TryGetProperty(field, out _), $"No error for '{field}': {json.GetRawText()}");
    }

    /// <summary>The leak test for one tenant-owned page: <paramref name="owner"/> creates a row and <paramref name="other"/>
    /// (another tenant) can't list, open, change or delete it, while the owner still can.</summary>
    public static async Task AssertIsolatedAsync(PageApi owner, PageApi other, object body)
    {
        var id = await owner.CreateAsync(body);
        Assert.DoesNotContain(await other.ListAsync(), r => r.GetProperty("id").GetInt32() == id);
        await other.ExpectAsync(HttpStatusCode.NotFound, HttpMethod.Get, id);
        await other.ExpectAsync(HttpStatusCode.NotFound, HttpMethod.Put, id, body);
        await other.ExpectAsync(HttpStatusCode.NotFound, HttpMethod.Delete, id);
        await owner.GetAsync(id);
    }
}
