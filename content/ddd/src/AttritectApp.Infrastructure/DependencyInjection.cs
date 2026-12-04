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
        var database = scope.ServiceProvider.GetRequiredService<AppDbContext>().Database;
        if (database.GetMigrations().Any())
            await database.MigrateAsync(cancellationToken);
        else
            await database.EnsureCreatedAsync(cancellationToken);
    }
}
