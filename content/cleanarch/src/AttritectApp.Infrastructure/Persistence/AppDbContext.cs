using AttritectApp.Domain.Catalog;
#if (tenancy)
using AttritectApp.Domain.Tenancy;
#endif
using Microsoft.EntityFrameworkCore;

namespace AttritectApp.Infrastructure.Persistence;

/// <summary>The application's EF Core context.</summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();
#if (tenancy)

    public DbSet<Tenant> Tenants => Set<Tenant>();
#endif

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        modelBuilder.ApplyCrudConventions(this);   // soft-delete filter; unique indexes ignore deleted rows (call last)
    }
}
