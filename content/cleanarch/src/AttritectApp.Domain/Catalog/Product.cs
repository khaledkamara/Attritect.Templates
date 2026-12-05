using Attritect.Contracts;

namespace AttritectApp.Domain.Catalog;

/// <summary>Where a product is in its life.</summary>
public enum ProductStatus
{
    Draft = 1,
    Active = 2,
    Discontinued = 3,
}

/// <summary>
/// A product. <see cref="IFullAudited"/> gives it soft delete and created/modified/deleted at and by, filled in by
/// the engine on every save.
/// </summary>
public class Product : IFullAudited
{
    public int Id { get; set; }
#if (tenancy)

    public int TenantId { get; set; }                  // the owning tenant: set and checked by the engine, never by the request
#endif

    public string Name { get; set; } = "";

    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public ProductStatus Status { get; set; } = ProductStatus.Active;

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? DeletedAt { get; set; }

    public string? DeletedBy { get; set; }
}
