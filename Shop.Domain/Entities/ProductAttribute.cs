using Shop.Domain.Common;

namespace Shop.Domain.Entities;

public class ProductAttribute : BaseEntity
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public string Key { get; set; } = string.Empty;    // مثلا: رنگ
    public string Value { get; set; } = string.Empty;  // مثلا: مشکی
}