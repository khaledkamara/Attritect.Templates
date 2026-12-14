using AttritectApp.Data.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AttritectApp.Tests;

/// <summary>Runs the real app on a fresh SQLite file per test class, whatever database the app itself uses.</summary>
public sealed class AppFactory : WebApplicationFactory<Program>
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"attritectapp-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.UseEnvironment("Testing");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.AddDbContext<AppDbContext>(o => o.UseSqlite($"Data Source={_dbPath};Pooling=False"));
        });
    }

    /// <summary>One page's API, for short tests (see <see cref="PageApi"/>).</summary>
    public PageApi Page(string page) =>
#if (tenancy)
        new(CreateTenantClient(1), page);

    /// <summary>One page's API as a user of the given tenant.</summary>
    public PageApi Page(string page, int tenantId) => new(CreateTenantClient(tenantId), page);
#else
        new(CreateClient(), page);
#endif

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        try { File.Delete(_dbPath); }
        catch (IOException) { /* best effort */ }
    }
}
