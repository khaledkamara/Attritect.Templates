using Attritect.Abstractions;
using AttritectApp.Domain.Catalog;

namespace AttritectApp.Application.Catalog;

/// <summary>Categories are changed through their own methods too.</summary>
public class CategoryAdapter : ICrudDomainAdapter<CategoryModel, Category>
{
    public Task<Category> CreateAsync(CategoryModel model, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);
        return Task.FromResult(Category.Create(model.Name, model.Description, model.IsActive));
    }

    public Task UpdateAsync(CategoryModel model, Category entity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(entity);
        entity.Rename(model.Name);
        entity.Describe(model.Description);
        entity.SetActive(model.IsActive);
        return Task.CompletedTask;
    }
}
