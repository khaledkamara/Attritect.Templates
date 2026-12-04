using Attritect.Abstractions;

namespace PAGE_NAMESPACE;

/// <summary>Business rules for the PAGE_ITEM_TITLE page that attributes can't express. Found automatically.</summary>
public class AttritectPageEvents : CrudPageEvents<AttritectPageModel>
{
    protected override Task OnValidatingAsync(Validating<AttritectPageModel> e, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(e);
        // Example: if (...) e.AddError("name", "Explain the rule.");   → 400 on that field
        return Task.CompletedTask;
    }
}
