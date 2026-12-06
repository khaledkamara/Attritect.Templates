using System.Net;

namespace AttritectApp.Tests;

/// <summary>The API starts and serves its page list. Add a test class like this one for every page you add.</summary>
public class ApiTests(AppFactory factory) : IClassFixture<AppFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task The_api_lists_its_pages()
    {
#if (tenancy)
        using var client = factory.CreateHostClient();
#else
        using var client = factory.CreateClient();
#endif
        using var response = await client.GetAsync("/api/crud/pages", Ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
