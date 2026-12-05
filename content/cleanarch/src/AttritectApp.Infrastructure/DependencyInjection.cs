#if (tenancy)
using AttritectApp.Domain.Tenancy;
#endif
using AttritectApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AttritectApp.Infrastructure;

/// <summary>Registers the Infrastructure layer.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
#if (sqlserver)
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
#else
        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
#endif
        return services;
    }

    /// <summary>
    /// Development and tests: applies the migrations, or creates the tables from the model while the project has none
    /// yet. When you add your first migration (README), delete the development database once.
    /// Production applies migrations in the deploy step, not at startup.
    /// </summary>
    public static async Task PrepareDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(services);
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (db.Database.GetMigrations().Any())
            await db.Database.MigrateAsync(cancellationToken);
        else
            await db.Database.EnsureCreatedAsync(cancellationToken);
#if (tenancy)

        // Two demo tenants (ids 1 and 2) to try the API with the X-Tenant header. Development and tests only.
        if (!await db.Tenants.AnyAsync(cancellationToken))
        {
            db.Tenants.AddRange(new Tenant { Name = "Demo tenant 1" }, new Tenant { Name = "Demo tenant 2" });
            await db.SaveChangesAsync(cancellationToken);
        }
#endif
    }
}
