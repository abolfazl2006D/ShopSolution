using Shop.Domain.Common;

namespace Shop.Domain.Entities;

public class Cart : BaseEntity
{
    public string? UserId { get; set; }
    public AppUser? User { get; set; }
    public string? SessionId { get; set; }

    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();

    public decimal TotalPrice => Items?.Sum(i => i.Price * i.Quantity) ?? 0;
    public int TotalCount => Items?.Sum(i => i.Quantity) ?? 0;
}

public class CartItem : BaseEntity
{
    public int CartId { get; set; }
    public Cart Cart { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }
    public decimal Price { get; set; }   // قیمت لحظه افزودن (اسنپ‌شات)
}