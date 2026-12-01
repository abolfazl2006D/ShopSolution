using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Enums;
using Shop.Infrastructure.Persistence;
using Shop.Web.Areas.Admin.Models;

namespace Shop.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class OrdersController : Controller
{
    private readonly AppDbContext _db;

    public OrdersController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var orders = await _db.Orders
            .Include(o => o.User)
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var vm = new OrderListViewModel
        {
            Orders = orders.Select(o => new OrderItemRow
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                UserName = o.User?.Email ?? "-",
                ReceiverName = o.ReceiverName,
                CreatedAt = o.CreatedAt,
                Total = o.Total,
                StatusText = GetStatusText(o.Status),
                StatusCss = GetStatusCss(o.Status),
                ItemCount = o.Items.Sum(i => i.Quantity)
            }).ToList()
        };
        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _db.Orders
            .Include(o => o.User)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        var allStatuses = Enum.GetValues<OrderStatus>().ToList();
        var vm = new OrderDetailsAdminViewModel
        {
            Order = order,
            CurrentStatusText = GetStatusText(order.Status),
            CurrentStatusCss = GetStatusCss(order.Status),
            StatusOptions = allStatuses.Select(s => new StatusOption
            {
                Value = (int)s,
                Text = GetStatusText(s),
                Selected = s == order.Status
            }).ToList()
        };
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> ChangeStatus(int id, OrderStatus newStatus)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order == null) return NotFound();

        order.Status = newStatus;
        
        if (newStatus == OrderStatus.Paid || newStatus == OrderStatus.Processing
            || newStatus == OrderStatus.Shipped || newStatus == OrderStatus.Delivered)
            order.PaymentStatus = PaymentStatus.Paid;

        order.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();

        TempData["Success"] = "وضعیت سفارش با موفقیت به‌روزرسانی شد.";
        return RedirectToAction(nameof(Details), new { id });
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
        OrderStatus.Pending => "bg-warning text-dark",
        OrderStatus.Paid => "bg-success",
        OrderStatus.Processing => "bg-info text-dark",
        OrderStatus.Shipped => "bg-primary",
        OrderStatus.Delivered => "bg-success",
        OrderStatus.Cancelled => "bg-danger",
        _ => "bg-secondary"
    };
}