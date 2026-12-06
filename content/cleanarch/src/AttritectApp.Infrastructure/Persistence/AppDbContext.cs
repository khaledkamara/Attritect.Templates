#if (!empty)
using AttritectApp.Domain.Catalog;
#endif
#if (tenancy)
using AttritectApp.Domain.Tenancy;
#endif
using Microsoft.EntityFrameworkCore;

namespace AttritectApp.Infrastructure.Persistence;

/// <summary>The application's EF Core context.</summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
#if (!empty)
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();
#endif
#if (tenancy)
#if (!empty)

#endif
    public DbSet<Tenant> Tenants => Set<Tenant>();
#endif
#if (!empty || tenancy)

#endif
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        modelBuilder.ApplyCrudConventions(this);   // soft-delete filter; unique indexes ignore deleted rows (call last)
    }
}
