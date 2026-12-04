using System.ComponentModel.DataAnnotations;
using Attritect.Abstractions;
using AttritectApp.Domain.Catalog;

namespace AttritectApp.Application.Catalog;

/// <summary>The Products page: list, search, form and validation in one class (/api/crud/products).</summary>
[CrudPage("products", Entity = typeof(Product), Title = "Products", ItemTitle = "Product", Group = "Catalog",
    DefaultSort = "Name", LookupText = "Name")]
public class ProductModel
{
    public int Id { get; set; }

    [Grid(Sortable = true), Search(Op.Contains), Field, Required, SafeText(100), Unique]
    public string Name { get; set; } = "";

    [Lookup(typeof(CategoryModel)), Search(Op.Eq), Field(Label = "Category"), Required]
    public int CategoryId { get; set; }

    [Grid(Title = "Category", Sortable = true)]
    public string? CategoryName { get; set; }                     // flattened: reads Category.Name in SQL

    [Grid(Sortable = true, Format = "N2"), Search(Op.Between), Field, Range(typeof(decimal), "0", "1000000")]
    public decimal Price { get; set; }

    [Grid, Field, Range(0, 1000000)]
    public int Stock { get; set; }

    [Grid, Search(Op.In), Field]
    public ProductStatus Status { get; set; } = ProductStatus.Active;   // initial value: forms prefill it

    [Grid(Title = "Created", Sortable = true)]
    public DateTime CreatedAt { get; set; }                       // shown, never written
}
