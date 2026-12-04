using System.ComponentModel.DataAnnotations;
using Attritect.Abstractions;
#if (hasEntityNamespace)
using ENTITY_NAMESPACE;
#endif

namespace PAGE_NAMESPACE;

/// <summary>
/// The PAGE_ITEM_TITLE page: this class is the whole CRUD API at /api/crud/PAGE_ID. Add one property per column,
/// named like the entity's property, with [Grid] (list), [Search] (filter) and [Field] (form). See the
/// attritect-crud-page skill.
/// </summary>
[CrudPage("PAGE_ID", Entity = typeof(ENTITY_TYPE), Title = "PAGE_TITLE", ItemTitle = "PAGE_ITEM_TITLE",
    DefaultSort = "Name", LookupText = "Name")]
public class AttritectPageModel
{
    public int Id { get; set; }

    [Grid(Sortable = true), Search(Op.Contains), Field, Required, SafeText(100)]
    public string Name { get; set; } = "";
}
