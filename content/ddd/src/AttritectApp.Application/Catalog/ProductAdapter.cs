using Attritect.Abstractions;
using AttritectApp.Domain.Catalog;

namespace AttritectApp.Application.Catalog;

/// <summary>
/// The engine creates, updates and deletes products through the aggregate's methods instead of setting properties.
/// Found automatically. Validation, permissions, transactions and domain-event dispatch stay the engine's.
/// </summary>
public class ProductAdapter : ICrudDomainAdapter<ProductModel, Product>
{
    public Task<Product> CreateAsync(ProductModel model, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);
        return Task.FromResult(Product.Create(model.Name, model.CategoryId, model.Price, model.Stock, model.Status));
    }

    public Task UpdateAsync(ProductModel model, Product entity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(entity);
        entity.Rename(model.Name);
        entity.MoveTo(model.CategoryId);
        entity.ChangePrice(model.Price);
        if (model.Status == ProductStatus.Discontinued)
        {
            entity.SetStock(model.Stock);       // empty the stock first, then discontinue
            entity.ChangeStatus(model.Status);
        }
        else
        {
            entity.ChangeStatus(model.Status);  // reactivate first, then stock may come back
            entity.SetStock(model.Stock);
        }
        return Task.CompletedTask;
    }

    public Task DeletingAsync(Product entity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);
        entity.EnsureCanBeDeleted();
        return Task.CompletedTask;
    }
}
