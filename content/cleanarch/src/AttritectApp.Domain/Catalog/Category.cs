namespace AttritectApp.Domain.Catalog;

/// <summary>A product category.</summary>
public class Category
{
    public int Id { get; set; }
#if (tenancy)

    public int TenantId { get; set; }                  // the owning tenant: set and checked by the engine, never by the request
#endif

    public string Name { get; set; } = "";

    public string? Description { get; set; }

    public List<Product> Products { get; } = [];
}
