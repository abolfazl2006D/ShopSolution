namespace Shop.Web.Areas.Admin.Models;

public class OrderListViewModel
{
    public List<OrderItemRow> Orders { get; set; } = new();
}

public class OrderItemRow
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string ReceiverName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public decimal Total { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public string StatusCss { get; set; } = string.Empty;
    public int ItemCount { get; set; }
}

public class OrderDetailsAdminViewModel
{
    public Domain.Entities.Order Order { get; set; } = null!;
    public List<StatusOption> StatusOptions { get; set; } = new();
    public string CurrentStatusText { get; set; } = string.Empty;
    public string CurrentStatusCss { get; set; } = string.Empty;
}

public class StatusOption
{
    public int Value { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool Selected { get; set; }
}

public class DashboardViewModel
{
    public int ProductsCount { get; set; }
    public int CategoriesCount { get; set; }
    public int OrdersCount { get; set; }
    public int UsersCount { get; set; }
    public decimal TotalSales { get; set; }
    public List<OrderItemRow> RecentOrders { get; set; } = new();

    // آمار فروش
    public decimal SalesToday { get; set; }
    public decimal SalesThisMonth { get; set; }
    public decimal SalesThisYear { get; set; }

    // آمار کاربران جدید
    public int NewUsersToday { get; set; }
    public int NewUsersThisWeek { get; set; }
    public int NewUsersThisMonth { get; set; }

    // داده‌های نمودار ۷ روز گذشته
    public List<string> Last7DaysLabels { get; set; } = new();
    public List<decimal> Last7DaysSales { get; set; } = new();
}