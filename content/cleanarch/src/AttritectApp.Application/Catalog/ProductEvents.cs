using Attritect.Abstractions;
using AttritectApp.Domain.Catalog;

namespace AttritectApp.Application.Catalog;

/// <summary>Business rules for the Products page that attributes can't express. Found automatically.</summary>
public class ProductEvents : CrudPageEvents<ProductModel>
{
    protected override Task OnValidatingAsync(Validating<ProductModel> e, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(e);
        if (e.Model.Status == ProductStatus.Discontinued && e.Model.Stock > 0)
            e.AddError("stock", "A discontinued product can't have stock.");          // 400, on the field
        return Task.CompletedTask;
    }

    protected override Task OnDeletingAsync(Deleting<ProductModel> e, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(e);
        if (e.Model.Stock > 0)
            e.Cancel("Sell or write off the stock before deleting the product.");     // 409
        return Task.CompletedTask;
    }
}
