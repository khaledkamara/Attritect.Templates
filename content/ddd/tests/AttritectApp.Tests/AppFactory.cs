using Attritect.Abstractions;
using AttritectApp.Domain.Catalog;
using AttritectApp.Infrastructure.Persistence;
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
    /// <summary>Domain events the app dispatched, for the tests to check.</summary>
    public DiscontinuedRecorder Events { get; } = new();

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
            services.AddSingleton(Events);
            services.AddSingleton<ICrudEventHandler<ProductDiscontinued>>(Events);   // listens next to the app's handler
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

/// <summary>Records <see cref="ProductDiscontinued"/> events.</summary>
public sealed class DiscontinuedRecorder : ICrudEventHandler<ProductDiscontinued>
{
    private readonly System.Collections.Concurrent.ConcurrentQueue<ProductDiscontinued> _seen = new();

    public IReadOnlyCollection<ProductDiscontinued> Seen => _seen;

    public Task HandleAsync(ProductDiscontinued e, CancellationToken cancellationToken)
    {
        _seen.Enqueue(e);
        return Task.CompletedTask;
    }
}
