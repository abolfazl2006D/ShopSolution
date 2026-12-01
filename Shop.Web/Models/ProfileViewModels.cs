using System.ComponentModel.DataAnnotations;

namespace Shop.Web.Models;

public class ProfileViewModel
{
    [Display(Name = "نام و نام خانوادگی")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "ایمیل")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "شماره تماس")]
    public string? PhoneNumber { get; set; }

    public DateTime RegisteredAt { get; set; }
    public int OrderCount { get; set; }
    public decimal WalletBalance { get; set; }
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "رمز فعلی الزامی است")]
    [DataType(DataType.Password)]
    [Display(Name = "رمز عبور فعلی")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "رمز جدید الزامی است")]
    [DataType(DataType.Password)]
    [MinLength(6, ErrorMessage = "رمز عبور باید حداقل ۶ کاراکتر باشد")]
    [Display(Name = "رمز عبور جدید")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "تکرار رمز جدید الزامی است")]
    [DataType(DataType.Password)]
    [Compare("NewPassword", ErrorMessage = "رمز جدید و تکرار آن یکسان نیستند")]
    [Display(Name = "تکرار رمز جدید")]
    public string ConfirmPassword { get; set; } = string.Empty;
    
}