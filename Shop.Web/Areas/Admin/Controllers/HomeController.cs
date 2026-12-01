using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Entities;
using Shop.Domain.Enums;
using Shop.Infrastructure.Persistence;
using Shop.Web.Areas.Admin.Models;

namespace Shop.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class HomeController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _userManager;

    public HomeController(AppDbContext db, UserManager<AppUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var now = DateTime.Now;
        var today = now.Date;
        var startOfMonth = new DateTime(now.Year, now.Month, 1);
        var startOfYear = new DateTime(now.Year, 1, 1);

        // روز هفته
        var startOfWeek = today.AddDays(-(int)now.DayOfWeek == 6 ? 0 : (int)now.DayOfWeek + 1);

        // مالی
        var paidStatuses = new[] { OrderStatus.Paid, OrderStatus.Processing, OrderStatus.Shipped, OrderStatus.Delivered };
        var paidOrders = _db.Orders.Where(o => paidStatuses.Contains(o.Status));

        var vm = new DashboardViewModel
        {
            ProductsCount = await _db.Products.CountAsync(),
            CategoriesCount = await _db.Categories.CountAsync(),
            OrdersCount = await _db.Orders.CountAsync(),
            UsersCount = await _userManager.Users.CountAsync(),

            TotalSales = await paidOrders.SumAsync(o => (decimal?)o.Total) ?? 0,
            SalesToday = await paidOrders.Where(o => o.CreatedAt >= today).SumAsync(o => (decimal?)o.Total) ?? 0,
            SalesThisMonth = await paidOrders.Where(o => o.CreatedAt >= startOfMonth).SumAsync(o => (decimal?)o.Total) ?? 0,
            SalesThisYear = await paidOrders.Where(o => o.CreatedAt >= startOfYear).SumAsync(o => (decimal?)o.Total) ?? 0,

            NewUsersToday = await _userManager.Users.CountAsync(u => u.RegisteredAt >= today),
            NewUsersThisWeek = await _userManager.Users.CountAsync(u => u.RegisteredAt >= startOfWeek),
            NewUsersThisMonth = await _userManager.Users.CountAsync(u => u.RegisteredAt >= startOfMonth)
        };

        // لیست هفته
        for (int i = 6; i >= 0; i--)
        {
            var day = today.AddDays(-i);
            var nextDay = day.AddDays(1);

            vm.Last7DaysLabels.Add(day.ToString("MM/dd"));
            vm.Last7DaysSales.Add(await paidOrders
                .Where(o => o.CreatedAt >= day && o.CreatedAt < nextDay)
                .SumAsync(o => (decimal?)o.Total) ?? 0);
        }

        // 5 سفارش آخر
        vm.RecentOrders = await _db.Orders
            .Include(o => o.User)
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .Take(5)
            .Select(o => new OrderItemRow
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                UserName = o.User!.Email ?? "-",
                ReceiverName = o.ReceiverName,
                CreatedAt = o.CreatedAt,
                Total = o.Total,
                ItemCount = o.Items.Sum(i => i.Quantity),
                StatusText = o.Status == OrderStatus.Pending ? "در انتظار پرداخت"
                    : o.Status == OrderStatus.Paid ? "پرداخت شده"
                    : o.Status == OrderStatus.Processing ? "در حال پردازش"
                    : o.Status == OrderStatus.Shipped ? "ارسال شده"
                    : o.Status == OrderStatus.Delivered ? "تحویل شده"
                    : "لغو شده",
                StatusCss = o.Status == OrderStatus.Pending ? "bg-warning text-dark"
                    : o.Status == OrderStatus.Cancelled ? "bg-danger"
                    : o.Status == OrderStatus.Shipped ? "bg-primary"
                    : "bg-success"
            })
            .ToListAsync();

        return View(vm);
    }
}