using System.ComponentModel.DataAnnotations;

namespace Shop.Web.Models;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "نام گیرنده الزامی است")]
    [Display(Name = "نام و نام خانوادگی گیرنده")]
    public string ReceiverName { get; set; } = string.Empty;

    [Required(ErrorMessage = "شماره تماس الزامی است")]
    [Display(Name = "شماره تماس")]
    [RegularExpression(@"^09\d{9}$", ErrorMessage = "شماره موبایل صحیح نیست (مثلا 09121234567)")]
    public string ReceiverPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "استان الزامی است")]
    [Display(Name = "استان")]
    public string Province { get; set; } = string.Empty;

    [Required(ErrorMessage = "شهر الزامی است")]
    [Display(Name = "شهر")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "آدرس الزامی است")]
    [Display(Name = "آدرس کامل")]
    public string AddressLine { get; set; } = string.Empty;

    [Display(Name = "کد پستی")]
    public string? PostalCode { get; set; }

    [Display(Name = "توضیحات (اختیاری)")]
    public string? Note { get; set; }

    public Shop.Infrastructure.Services.CartViewModel Cart { get; set; } = new();
}

public class OrderHistoryViewModel
{
    public List<OrderRow> Orders { get; set; } = new();
}

public class OrderRow
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public decimal Total { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public string StatusCss { get; set; } = string.Empty;
    public int ItemCount { get; set; }
}