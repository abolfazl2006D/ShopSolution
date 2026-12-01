namespace Shop.Web.Models;

public class HomeViewModel
{
    public List<CategoryVm> Categories { get; set; } = new();
    public List<ProductVm> FeaturedProducts { get; set; } = new();
    public List<ProductVm> NewestProducts { get; set; } = new();
}

public class CategoryVm
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class ProductVm
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string? MainImagePath { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public int Stock { get; set; }

    public bool HasDiscount => DiscountPrice.HasValue && DiscountPrice < Price;
    public decimal FinalPrice => HasDiscount ? DiscountPrice!.Value : Price;
}