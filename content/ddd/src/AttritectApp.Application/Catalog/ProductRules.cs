using Attritect.Abstractions;

namespace AttritectApp.Application.Catalog;

/// <summary>
/// Rules across aggregates live here, not in the Product aggregate: a product can't go into an inactive category.
/// <see cref="ICrudReader{TModel}"/> reads the category page as the caller sees it, and needs only
/// Attritect.Abstractions, so this layer stays strict. Found automatically.
/// </summary>
public class ProductRules(ICrudReader<CategoryModel> categories) : CrudPageEvents<ProductModel>
{
    protected override async Task OnValidatingAsync(Validating<ProductModel> e, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(e);

        // Null (an unknown category) is left to the engine's lookup check, which answers with a field error.
        if (await categories.FindAsync(e.Model.CategoryId, cancellationToken) is { IsActive: false } category)
            e.AddError("categoryId", "Category '{0}' is not active.", category.Name);
    }
}
