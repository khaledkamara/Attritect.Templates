using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace AttritectApp.Tests;

/// <summary>
/// The leak test: one tenant's data never reaches another tenant, through any endpoint. Keep it green, and add the
/// same checks for every tenant-owned page you add.
/// </summary>
public class TenancyTests(AppFactory factory) : IClassFixture<AppFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;
    private readonly HttpClient _tenant1 = factory.CreateTenantClient(1);
    private readonly HttpClient _tenant2 = factory.CreateTenantClient(2);

    private static async Task<int> CreateAsync(HttpClient client, string page, object body)
    {
        using var response = await client.PostAsJsonAsync($"/api/crud/{page}", body, Ct);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>(Ct)).GetProperty("id").GetInt32();
    }

    private static async Task<JsonElement[]> ListAsync(HttpClient client, string page) =>
        [.. (await client.GetFromJsonAsync<JsonElement>($"/api/crud/{page}", Ct)).GetProperty("items").EnumerateArray()];

#if (!empty)
    [Fact]
    public async Task A_tenant_never_sees_or_changes_another_tenants_rows()
    {
        var categoryId = await CreateAsync(_tenant1, "categories", new { name = "Secret tools" });
        var productId = await CreateAsync(_tenant1, "products", new { name = "Secret drill", categoryId, price = 99m, stock = 0 });

        // Lists, search and lookups: nothing from tenant 1.
        Assert.DoesNotContain(await ListAsync(_tenant2, "products"), p => p.GetProperty("id").GetInt32() == productId);
        Assert.DoesNotContain(await ListAsync(_tenant2, "categories"), c => c.GetProperty("id").GetInt32() == categoryId);
        var search = await _tenant2.GetFromJsonAsync<JsonElement>("/api/crud/products?f.name=secret", Ct);
        Assert.Empty(search.GetProperty("items").EnumerateArray());

        // Direct access by id: 404, as if the row didn't exist.
        using (var get = await _tenant2.GetAsync($"/api/crud/products/{productId}", Ct))
            Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        using (var update = await _tenant2.PutAsJsonAsync($"/api/crud/products/{productId}",
                   new { id = productId, name = "Stolen", categoryId, price = 1m, stock = 0, status = 2 }, Ct))
            Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        using (var delete = await _tenant2.DeleteAsync($"/api/crud/products/{productId}", Ct))
            Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);

        // Linking to another tenant's row is refused.
        using (var link = await _tenant2.PostAsJsonAsync("/api/crud/products", new { name = "Borrowed", categoryId, price = 1m }, Ct))
            Assert.Equal(HttpStatusCode.BadRequest, link.StatusCode);

        // Tenant 1 still has its row, unchanged.
        var own = await _tenant1.GetFromJsonAsync<JsonElement>($"/api/crud/products/{productId}", Ct);
        Assert.Equal("Secret drill", own.GetProperty("name").GetString());
    }

    [Fact]
    public async Task The_tenant_comes_from_the_sign_in_never_from_the_request()
    {
        // A tenant 2 user sends tenantId = 1 in the body: the engine ignores it and stamps tenant 2.
        var categoryId = await CreateAsync(_tenant2, "categories", new { name = "Mine", tenantId = 1 });

        Assert.DoesNotContain(await ListAsync(_tenant1, "categories"), c => c.GetProperty("id").GetInt32() == categoryId);
        Assert.Contains(await ListAsync(_tenant2, "categories"), c => c.GetProperty("id").GetInt32() == categoryId);
    }

    [Fact]
    public async Task Names_are_unique_within_a_tenant_not_across_tenants()
    {
        await CreateAsync(_tenant1, "categories", new { name = "Garden" });
        await CreateAsync(_tenant2, "categories", new { name = "Garden" });          // another tenant: allowed

        using var duplicate = await _tenant1.PostAsJsonAsync("/api/crud/categories", new { name = "Garden" }, Ct);
        Assert.Equal(HttpStatusCode.BadRequest, duplicate.StatusCode);              // same tenant: refused
    }

#else
    /// <summary>
    /// The leak test for one tenant-owned page: tenant 1 creates a row from <paramref name="body"/>, and tenant 2 can't
    /// list, open, change or delete it. Call it once for every tenant-owned page you add, for example
    /// <c>[Fact] public Task Courses_are_isolated() => AssertIsolatedAsync("courses", new { title = "Secret" });</c>,
    /// and test that a lookup to another tenant's row is refused (400).
    /// </summary>
    protected async Task AssertIsolatedAsync(string page, object body)
    {
        var id = await CreateAsync(_tenant1, page, body);

        Assert.DoesNotContain(await ListAsync(_tenant2, page), r => r.GetProperty("id").GetInt32() == id);
        using (var get = await _tenant2.GetAsync($"/api/crud/{page}/{id}", Ct))
            Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        using (var update = await _tenant2.PutAsJsonAsync($"/api/crud/{page}/{id}", body, Ct))
            Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        using (var delete = await _tenant2.DeleteAsync($"/api/crud/{page}/{id}", Ct))
            Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        using (var own = await _tenant1.GetAsync($"/api/crud/{page}/{id}", Ct))
            Assert.Equal(HttpStatusCode.OK, own.StatusCode);
    }

#endif
    [Fact]
    public async Task Tenants_are_managed_by_the_host_only()
    {
        using var host = factory.CreateHostClient();
        var tenantId = await CreateAsync(host, "tenants", new { name = "Acme" });
        Assert.True(tenantId > 2);

        using var byTenant = await _tenant1.PostAsJsonAsync("/api/crud/tenants", new { name = "Mine now" }, Ct);
        Assert.Equal(HttpStatusCode.Forbidden, byTenant.StatusCode);

        var visible = await ListAsync(_tenant1, "tenants");                           // its own tenant only
        Assert.Equal(1, Assert.Single(visible).GetProperty("id").GetInt32());

        using var foreign = await _tenant2.GetAsync("/api/crud/tenants/1", Ct);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
    }
}
