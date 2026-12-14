using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace AttritectApp.Tests;

/// <summary>The sample pages, end to end over HTTP. <see cref="PageApi"/> keeps each test to a few lines.</summary>
public class CatalogTests(AppFactory factory) : IClassFixture<AppFactory>
{
#if (tenancy)
    private readonly HttpClient _client = factory.CreateTenantClient(1);   // a user of demo tenant 1
#else
    private readonly HttpClient _client = factory.CreateClient();
#endif
    private static CancellationToken Ct => TestContext.Current.CancellationToken;
    private readonly PageApi _categories = factory.Page("categories");
    private readonly PageApi _products = factory.Page("products");

    [Fact]
    public async Task Products_round_trip_with_a_category_lookup_and_search()
    {
        var categoryId = await _categories.CreateAsync(new { name = "Tools" });
        var id = await _products.CreateAsync(new { name = "Hammer", categoryId, price = 12.5m, stock = 0 });
        Assert.Equal(2, (await _products.GetAsync(id)).GetProperty("status").GetInt32());     // the initial value: Active

        var row = Assert.Single(await _products.ListAsync("f.name=ham&sort=name:asc"));
        Assert.Equal("Tools", row.GetProperty("categoryName").GetString());                   // flattened from the category

        await _products.UpdateAsync(id, new { id, name = "Hammer", categoryId, price = 14m, stock = 0, status = 2 });
        await _products.DeleteAsync(id);
        await _products.ExpectAsync(HttpStatusCode.NotFound, HttpMethod.Get, id);              // soft-deleted: hidden
    }

    [Fact]
    public async Task Validation_and_page_rules_answer_with_the_field()
    {
        var categoryId = await _categories.CreateAsync(new { name = "Garden" });

        await _products.ExpectInvalidAsync(new { categoryId }, "name");                                           // Name is required
        await _products.ExpectInvalidAsync(new { name = "Old rake", categoryId, price = 5m, stock = 3, status = 3 }, "stock");   // ProductEvents rule
        await _products.ExpectAsync(HttpStatusCode.BadRequest, HttpMethod.Post, body: new { name = "Shovel", categoryId = 999_999 });   // lookups are checked on save
    }

    [Fact]
    public async Task A_product_with_stock_cannot_be_deleted()
    {
        var categoryId = await _categories.CreateAsync(new { name = "Paint" });
        var id = await _products.CreateAsync(new { name = "Blue paint", categoryId, price = 9m, stock = 4 });

        await _products.ExpectAsync(HttpStatusCode.Conflict, HttpMethod.Delete, id);               // ProductEvents.OnDeletingAsync
    }

    [Fact]
    public async Task The_schema_follows_the_request_language()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/crud/products/schema");
        request.Headers.AcceptLanguage.ParseAdd("ar");
        using var response = await _client.SendAsync(request, Ct);
        var schema = await response.Content.ReadFromJsonAsync<JsonElement>(Ct);

        Assert.Equal("rtl", schema.GetProperty("direction").GetString());
        Assert.Equal("المنتجات", schema.GetProperty("title").GetString());               // SharedResource.ar.resx
    }
}
