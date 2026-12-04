namespace AttritectApp.Domain.Catalog;

/// <summary>A product category: created and changed only through its methods.</summary>
public class Category : AggregateRoot
{
    private Category() { }   // for EF Core

    public int Id { get; private set; }

    public string Name { get; private set; } = "";

    public string? Description { get; private set; }

    public static Category Create(string name, string? description)
    {
        var category = new Category();
        category.Rename(name);
        category.Describe(description);
        return category;
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("A category needs a name.");
        Name = name.Trim();
    }

    public void Describe(string? description) => Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
}
