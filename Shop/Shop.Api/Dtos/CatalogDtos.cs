using System.ComponentModel.DataAnnotations;
using Shop.DAL.Entities;

namespace Shop.Api.Dtos;

public record CategoryDto(int Id, string Name, string? Description);

public record SaveCategoryDto(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [StringLength(500)] string? Description);

public record ProductDto(
    int Id,
    int CategoryId,
    string Sku,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    bool IsActive);

public record ProductListItemDto(
    int Id,
    string CategoryName,
    string Sku,
    string Name,
    decimal Price,
    int Stock);

public record ProductDetailsDto(
    int Id,
    int CategoryId,
    string CategoryName,
    string Sku,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    bool IsActive);

public record SaveProductDto(
    [Range(1, int.MaxValue)] int CategoryId,
    [Required, RegularExpression("^[A-Z0-9-]{3,20}$", ErrorMessage = "Артикул має містити 3–20 символів (великі латинські літери, цифри або дефіс)")] string Sku,
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [StringLength(1000)] string? Description,
    [Range(0.01, 10000000, ErrorMessage = "Ціна має бути більшою за 0")] decimal Price,
    [Range(0, int.MaxValue, ErrorMessage = "Залишок не може бути від'ємним")] int Stock,
    bool IsActive);

public class ProductQuery : PageQuery
{
    public int? CategoryId { get; set; }

    [StringLength(100)]
    public string? Search { get; set; }

    [RegularExpression("^(name|price)$", ErrorMessage = "sortBy: name або price")]
    public string? SortBy { get; set; }

    public bool Desc { get; set; }
}

public static class MappingExtensions
{
    public static CategoryDto ToDto(this Category category) =>
        new(category.Id, category.Name, category.Description);

    public static ProductDto ToDto(this Product product) =>
        new(
            product.Id,
            product.CategoryId,
            product.Sku,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.IsActive);
}
