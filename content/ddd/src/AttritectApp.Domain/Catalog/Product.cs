namespace AttritectApp.Domain.Catalog;

/// <summary>Where a product is in its life.</summary>
public enum ProductStatus
{
    Draft = 1,
    Active = 2,
    Discontinued = 3,
}

/// <summary>Raised when a product is discontinued.</summary>
public sealed record ProductDiscontinued(int ProductId, string Name);

/// <summary>Raised when a product's price changes.</summary>
public sealed record ProductPriceChanged(int ProductId, decimal OldPrice, decimal NewPrice);

/// <summary>
/// A product aggregate. Its state changes only through methods that keep its rules: a price is never negative, a
/// discontinued product has no stock, a product with stock can't be deleted.
/// </summary>
public class Product : AggregateRoot
{
    private Product() { }   // for EF Core

    public int Id { get; private set; }

    public string Name { get; private set; } = "";

    public int CategoryId { get; private set; }

    public Category? Category { get; private set; }

    public decimal Price { get; private set; }

    public int Stock { get; private set; }

    public ProductStatus Status { get; private set; } = ProductStatus.Draft;

    public static Product Create(string name, int categoryId, decimal price, int stock, ProductStatus status)
    {
        var product = new Product { CategoryId = categoryId };
        product.Rename(name);
        product.ChangePrice(price);
        product.SetStock(stock);
        product.ChangeStatus(status);
        product.ClearDomainEvents();             // creating isn't a price change or a discontinuation
        return product;
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("A product needs a name.");
        Name = name.Trim();
    }

    public void MoveTo(int categoryId) => CategoryId = categoryId;

    public void ChangePrice(decimal price)
    {
        if (price < 0) throw new DomainException("A price can't be negative.");
        if (price == Price) return;
        var old = Price;
        Price = price;
        Raise(new ProductPriceChanged(Id, old, price));
    }

    public void SetStock(int stock)
    {
        if (stock < 0) throw new DomainException("Stock can't be negative.");
        if (stock > 0 && Status == ProductStatus.Discontinued) throw new DomainException("A discontinued product can't have stock.");
        Stock = stock;
    }

    public void ChangeStatus(ProductStatus status)
    {
        if (status == Status) return;
        if (status == ProductStatus.Discontinued)
        {
            if (Stock > 0) throw new DomainException("A discontinued product can't have stock.");
            Raise(new ProductDiscontinued(Id, Name));
        }
        Status = status;
    }

    /// <summary>Called before a delete.</summary>
    public void EnsureCanBeDeleted()
    {
        if (Stock > 0) throw new DomainException("Sell or write off the stock before deleting the product.");
    }
}
