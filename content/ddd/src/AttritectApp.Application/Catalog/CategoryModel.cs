using System.ComponentModel.DataAnnotations;
using Attritect.Abstractions;
using AttritectApp.Domain.Catalog;

namespace AttritectApp.Application.Catalog;

/// <summary>The Categories page: this class is the whole CRUD API at /api/crud/categories.</summary>
[CrudPage("categories", Entity = typeof(Category), Title = "Categories", ItemTitle = "Category", Group = "Catalog",
    DefaultSort = "Name", LookupText = "Name")]
public class CategoryModel
{
    public int Id { get; set; }

    [Grid(Sortable = true), Search(Op.Contains), Field, Required, SafeText(100), Unique]
    public string Name { get; set; } = "";

    [Field(Type = FieldType.TextArea), SafeText(500)]
    public string? Description { get; set; }

    [Grid, Search(Op.Eq), Field(Label = "Active")]
    public bool IsActive { get; set; } = true;
}
