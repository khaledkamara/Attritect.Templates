using AttritectApp.Domain.Catalog;
#if (tenancy)
using AttritectApp.Domain.Tenancy;
#endif
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AttritectApp.Infrastructure.Persistence.Configurations;

internal sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");
        builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(500);
#if (tenancy)
        builder.HasIndex(c => new { c.TenantId, c.Name }).IsUnique();     // unique within a tenant
        builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Restrict);
#else
        builder.HasIndex(c => c.Name).IsUnique();
#endif
    }
}
