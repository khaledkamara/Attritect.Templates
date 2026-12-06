using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace AttritectApp.Tests;

/// <summary>The sample pages, end to end over HTTP, with the rules kept by the domain model.</summary>
public class CatalogTests(AppFactory factory) : IClassFixture<AppFactory>
{
    private readonly HttpClient _client = factory.CreateClient();
    private readonly AppFactory _factory = factory;
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private async Task<int> CreateCategoryAsync(string name)
    {
        using var response = await _client.PostAsJsonAsync("/api/crud/categories", new { name }, Ct);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>(Ct)).GetProperty("id").GetInt32();
    }

    [Fact]
    public async Task Products_round_trip_with_a_category_lookup_and_search()
    {
        var categoryId = await CreateCategoryAsync("Tools");

        using var created = await _client.PostAsJsonAsync("/api/crud/products",
            new { name = "Hammer", categoryId, price = 12.5m, stock = 0 }, Ct);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var product = await created.Content.ReadFromJsonAsync<JsonElement>(Ct);
        var id = product.GetProperty("id").GetInt32();
        Assert.Equal(2, product.GetProperty("status").GetInt32());                    // the initial value: Active

        var found = await _client.GetFromJsonAsync<JsonElement>("/api/crud/products?f.name=ham&sort=name:asc", Ct);
        var row = Assert.Single(found.GetProperty("items").EnumerateArray());
        Assert.Equal("Tools", row.GetProperty("categoryName").GetString());           // flattened from the category

        using var updated = await _client.PutAsJsonAsync($"/api/crud/products/{id}",
            new { id, name = "Hammer", categoryId, price = 14m, stock = 0, status = 2 }, Ct);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);

        using var deleted = await _client.DeleteAsync($"/api/crud/products/{id}", Ct);
        Assert.True(deleted.IsSuccessStatusCode);
        using var gone = await _client.GetAsync($"/api/crud/products/{id}", Ct);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);                         // soft-deleted: hidden
    }

    [Fact]
    public async Task Validation_and_page_rules_answer_with_the_field()
    {
        var categoryId = await CreateCategoryAsync("Garden");

        using var missing = await _client.PostAsJsonAsync("/api/crud/products", new { categoryId }, Ct);
        Assert.Equal(HttpStatusCode.BadRequest, missing.StatusCode);                    // Name is required
        Assert.True((await missing.Content.ReadFromJsonAsync<JsonElement>(Ct)).GetProperty("errors").TryGetProperty("name", out _));

        using var discontinued = await _client.PostAsJsonAsync("/api/crud/products",
            new { name = "Old rake", categoryId, price = 5m, stock = 3, status = 3 }, Ct);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, discontinued.StatusCode);      // Product's own rule (DomainException)

        using var badCategory = await _client.PostAsJsonAsync("/api/crud/products", new { name = "Shovel", categoryId = 999_999 }, Ct);
        Assert.Equal(HttpStatusCode.BadRequest, badCategory.StatusCode);                // lookups are checked on save
    }

    [Fact]
    public async Task A_product_with_stock_cannot_be_deleted()
    {
        var categoryId = await CreateCategoryAsync("Paint");
        using var created = await _client.PostAsJsonAsync("/api/crud/products", new { name = "Blue paint", categoryId, price = 9m, stock = 4 }, Ct);
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>(Ct)).GetProperty("id").GetInt32();

        using var deleted = await _client.DeleteAsync($"/api/crud/products/{id}", Ct);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, deleted.StatusCode);            // Product.EnsureCanBeDeleted
    }

    [Fact]
    public async Task An_inactive_category_takes_no_products()
    {
        using var category = await _client.PostAsJsonAsync("/api/crud/categories", new { name = "Archive", isActive = false }, Ct);
        var categoryId = (await category.Content.ReadFromJsonAsync<JsonElement>(Ct)).GetProperty("id").GetInt32();

        using var refused = await _client.PostAsJsonAsync("/api/crud/products", new { name = "Old lamp", categoryId, price = 5m }, Ct);
        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);                    // ProductRules, through ICrudReader
        var errors = (await refused.Content.ReadFromJsonAsync<JsonElement>(Ct)).GetProperty("errors");
        Assert.Equal("Category 'Archive' is not active.", errors.GetProperty("categoryId")[0].GetString());

        using var arabic = new HttpRequestMessage(HttpMethod.Post, "/api/crud/products")
        {
            Content = JsonContent.Create(new { name = "Old lamp", categoryId, price = 5m }),
        };
        arabic.Headers.AcceptLanguage.ParseAdd("ar");
        using var arabicResponse = await _client.SendAsync(arabic, Ct);
        var arabicErrors = (await arabicResponse.Content.ReadFromJsonAsync<JsonElement>(Ct)).GetProperty("errors");
        Assert.Equal("التصنيف 'Archive' غير نشط.", arabicErrors.GetProperty("categoryId")[0].GetString());

        var activeId = await CreateCategoryAsync("Lighting");
        using var created = await _client.PostAsJsonAsync("/api/crud/products", new { name = "New lamp", categoryId = activeId, price = 9m }, Ct);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>(Ct)).GetProperty("id").GetInt32();

        using var moved = await _client.PutAsJsonAsync($"/api/crud/products/{id}",
            new { id, name = "New lamp", categoryId, price = 9m, stock = 0, status = 2 }, Ct);
        Assert.Equal(HttpStatusCode.BadRequest, moved.StatusCode);                      // updates follow the rule too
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

    [Fact]
    public async Task Discontinuing_a_product_raises_a_domain_event()
    {
        var categoryId = await CreateCategoryAsync("Seasonal");
        using var created = await _client.PostAsJsonAsync("/api/crud/products", new { name = "Snow globe", categoryId, price = 20m, stock = 2 }, Ct);
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>(Ct)).GetProperty("id").GetInt32();

        using var updated = await _client.PutAsJsonAsync($"/api/crud/products/{id}",
            new { id, name = "Snow globe", categoryId, price = 20m, stock = 0, status = 3 }, Ct);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);

        Assert.Contains(_factory.Events.Seen, e => e.ProductId == id && e.Name == "Snow globe");
    }
}
