using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Entities;
using Shop.Infrastructure.Persistence;
using System.Text.Json;

namespace Shop.Infrastructure.Services;

public class CartService
{
    private readonly AppDbContext _db;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private const string CartSessionKey = "CartItems";

    public CartService(AppDbContext db, IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _httpContextAccessor = httpContextAccessor;
    }

    // دریافت لیست اقلام سبد از Session
    private List<CartItem> GetCartItemsFromSession()
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        var json = session?.GetString(CartSessionKey);

        if (string.IsNullOrEmpty(json))
            return new List<CartItem>();

        // چون CartItem ارث‌بری داره، یه DTO سبک برای Session می‌سازیم
        var dtoList = JsonSerializer.Deserialize<List<CartItemSessionDto>>(json) ?? new();
        return dtoList.Select(d => new CartItem
        {
            ProductId = d.ProductId,
            Quantity = d.Quantity,
            Price = d.Price
        }).ToList();
    }

    // ذخیره اقلام سبد در Session
    private void SaveCartItemsToSession(List<CartItem> items)
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        var dtoList = items.Select(i => new CartItemSessionDto
        {
            ProductId = i.ProductId,
            Quantity = i.Quantity,
            Price = i.Price
        }).ToList();

        var json = JsonSerializer.Serialize(dtoList);
        session?.SetString(CartSessionKey, json);
    }

    // افزودن محصول به سبد
    public async Task AddToCartAsync(int productId, int quantity = 1)
    {
        var product = await _db.Products.FindAsync(productId);
        if (product == null) throw new Exception("محصول یافت نشد");

        var items = GetCartItemsFromSession();
        var existing = items.FirstOrDefault(i => i.ProductId == productId);

        if (existing != null)
        {
            existing.Quantity += quantity;
        }
        else
        {
            items.Add(new CartItem
            {
                ProductId = productId,
                Quantity = quantity,
                Price = product.FinalPrice // قیمت لحظه افزودن
            });
        }

        SaveCartItemsToSession(items);
    }

    // حذف محصول از سبد
    public void RemoveFromCart(int productId)
    {
        var items = GetCartItemsFromSession();
        items.RemoveAll(i => i.ProductId == productId);
        SaveCartItemsToSession(items);
    }

    // به‌روزرسانی تعداد
    public void UpdateQuantity(int productId, int quantity)
    {
        var items = GetCartItemsFromSession();
        var item = items.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            if (quantity <= 0)
                items.Remove(item);
            else
                item.Quantity = quantity;

            SaveCartItemsToSession(items);
        }
    }

    // دریافت سبد کامل با اطلاعات محصولات
    public async Task<CartViewModel> GetCartAsync()
    {
        var items = GetCartItemsFromSession();
        var productIds = items.Select(i => i.ProductId).ToList();

        var products = await _db.Products
            .Where(p => productIds.Contains(p.Id))
            .Include(p => p.Category)
            .ToListAsync();

        var result = new CartViewModel();
        foreach (var item in items)
        {
            var product = products.FirstOrDefault(p => p.Id == item.ProductId);
            if (product == null) continue;

            result.Items.Add(new CartItemViewModel
            {
                ProductId = product.Id,
                ProductName = product.Name,
                ImagePath = product.MainImagePath,
                Price = item.Price,
                Quantity = item.Quantity,
                Stock = product.Stock
            });
        }
        return result;
    }

    // خالی کردن سبد
    public void ClearCart()
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        session?.Remove(CartSessionKey);
    }

    // تعداد کل اقلام (برای نمایش در هدر)
    public int GetTotalItemsCount()
    {
        return GetCartItemsFromSession().Sum(i => i.Quantity);
    }
}

// DTO برای ذخیره در Session (چون CartItem پیچیده‌ست)
public class CartItemSessionDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}

// ViewModel برای نمایش سبد
public class CartViewModel
{
    public List<CartItemViewModel> Items { get; set; } = new();
    public decimal SubTotal => Items.Sum(i => i.Price * i.Quantity);
    public decimal ShippingCost => SubTotal > 5_000_000 ? 0 : 50_000; // ارسال رایگان بالای ۵ میلیون
    public decimal Total => SubTotal + ShippingCost;
}

public class CartItemViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int Stock { get; set; }
    public decimal LineTotal => Price * Quantity;
}