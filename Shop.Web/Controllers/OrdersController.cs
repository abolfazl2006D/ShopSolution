using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Entities;
using Shop.Domain.Enums;
using Shop.Infrastructure.Persistence;
using Shop.Infrastructure.Services;
using Shop.Web.Models;

namespace Shop.Web.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly AppDbContext _db;
    private readonly CartService _cartService;
    private readonly UserManager<AppUser> _userManager;

    public OrdersController(AppDbContext db, CartService cartService, UserManager<AppUser> userManager)
    {
        _db = db;
        _cartService = cartService;
        _userManager = userManager;
    }

    // صفحه ثبت سفارش
    public async Task<IActionResult> Checkout()
    {
        var cart = await _cartService.GetCartAsync();
        if (!cart.Items.Any())
        {
            TempData["Error"] = "سبد خرید شما خالی است.";
            return RedirectToAction("Index", "Cart");
        }

        var vm = new CheckoutViewModel { Cart = cart };
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var cart = await _cartService.GetCartAsync();
        if (!cart.Items.Any())
        {
            TempData["Error"] = "سبد خرید شما خالی است.";
            return RedirectToAction("Index", "Cart");
        }

        if (!ModelState.IsValid)
        {
            model.Cart = cart;
            return View(model);
        }

        var userId = _userManager.GetUserId(User)!;

        // ساخت شماره سفارش
        var orderNumber = $"ORD-{DateTime.Now:yyyyMMddHHmmss}";

        var order = new Order
        {
            UserId = userId,
            OrderNumber = orderNumber,
            Status = OrderStatus.Pending,
            PaymentStatus = PaymentStatus.Unpaid,
            ReceiverName = model.ReceiverName,
            ReceiverPhone = model.ReceiverPhone,
            Province = model.Province,
            City = model.City,
            AddressLine = model.AddressLine,
            PostalCode = model.PostalCode ?? "",
            SubTotal = cart.SubTotal,
            ShippingCost = cart.ShippingCost,
            DiscountAmount = 0,
            Total = cart.Total,
            Note = model.Note,
            Items = cart.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                ImagePath = i.ImagePath,
                UnitPrice = i.Price,
                Quantity = i.Quantity
            }).ToList()
        };

        _db.Orders.Add(order);

        // کاهش موجودی
        foreach (var item in cart.Items)
        {
            var product = await _db.Products.FindAsync(item.ProductId);
            if (product != null) product.Stock -= item.Quantity;
        }

        await _db.SaveChangesAsync();
        _cartService.ClearCart();

        TempData["Success"] = $"سفارش شما با شماره {orderNumber} با موفقیت ثبت شد.";
        return RedirectToAction(nameof(History));
    }

    // تاریخچه سفارشات
    public async Task<IActionResult> History()
    {
        var userId = _userManager.GetUserId(User)!;
        var orders = await _db.Orders
            .Where(o => o.UserId == userId)
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var vm = new OrderHistoryViewModel
        {
            Orders = orders.Select(o => new OrderRow
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                CreatedAt = o.CreatedAt,
                Total = o.Total,
                ItemCount = o.Items.Sum(i => i.Quantity),
                StatusText = GetStatusText(o.Status),
                StatusCss = GetStatusCss(o.Status)
            }).ToList()
        };
        return View(vm);
    }

    // جزئیات سفارش
    public async Task<IActionResult> Details(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

        if (order == null) return NotFound();
        return View(order);
    }

    private static string GetStatusText(OrderStatus s) => s switch
    {
        OrderStatus.Pending => "در انتظار پرداخت",
        OrderStatus.Paid => "پرداخت شده",
        OrderStatus.Processing => "در حال پردازش",
        OrderStatus.Shipped => "ارسال شده",
        OrderStatus.Delivered => "تحویل شده",
        OrderStatus.Cancelled => "لغو شده",
        _ => "نامشخص"
    };

    private static string GetStatusCss(OrderStatus s) => s switch
    {
        OrderStatus.Pending => "bg-warning",
        OrderStatus.Paid => "bg-success",
        OrderStatus.Processing => "bg-info",
        OrderStatus.Shipped => "bg-primary",
        OrderStatus.Delivered => "bg-success",
        OrderStatus.Cancelled => "bg-danger",
        _ => "bg-secondary"
    };
}