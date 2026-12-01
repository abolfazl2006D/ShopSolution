using System.ComponentModel.DataAnnotations;

namespace Shop.Web.Areas.Admin.Models;

public class WalletChargeViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public decimal CurrentBalance { get; set; }

    [Required(ErrorMessage = "مبلغ الزامی است")]
    [Range(1000, 1_000_000_000, ErrorMessage = "مبلغ باید بین ۱۰۰۰ تا ۱ میلیارد تومان باشد")]
    [Display(Name = "مبلغ شارژ (تومان)")]
    public decimal Amount { get; set; }

    [Display(Name = "توضیحات")]
    public string? Description { get; set; }
}