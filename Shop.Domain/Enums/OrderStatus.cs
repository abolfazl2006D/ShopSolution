namespace Shop.Domain.Enums;

public enum OrderStatus
{
    Pending = 0,      // در انتظار پرداخت
    Paid = 1,         // پرداخت شده
    Processing = 2,   // در حال پردازش
    Shipped = 3,      // ارسال شده
    Delivered = 4,    // تحویل شده
    Cancelled = 5     // لغو شده
}