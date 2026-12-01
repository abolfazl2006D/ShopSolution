namespace Shop.Web.Models;

public class ProductListViewModel
{
    public List<ProductVm> Products { get; set; } = new();
    public List<CategoryVm> Categories { get; set; } = new();
    public int? CurrentCategoryId { get; set; }
    public string? SearchQuery { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
}

public class ProductDetailsViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public string? MainImagePath { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public int Stock { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public List<ProductImageVm> Gallery { get; set; } = new();
    public List<ProductAttributeVm> Attributes { get; set; } = new();
    public List<ProductVm> RelatedProducts { get; set; } = new();

    public bool HasDiscount => DiscountPrice.HasValue && DiscountPrice < Price;
    public decimal FinalPrice => HasDiscount ? DiscountPrice!.Value : Price;
}

public class ProductImageVm { public int Id { get; set; } public string Path { get; set; } = ""; }
public class ProductAttributeVm { public string Key { get; set; } = ""; public string Value { get; set; } = ""; }