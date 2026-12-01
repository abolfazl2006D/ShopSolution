using Shop.Domain.Common;

namespace Shop.Domain.Entities;

public class ProductImage : BaseEntity
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public string Path { get; set; } = string.Empty;
    public int SortOrder { get; set; } = 0;
}