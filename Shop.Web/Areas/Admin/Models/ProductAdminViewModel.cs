using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Shop.Web.Areas.Admin.Models;

public class ProductAdminViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "نام محصول الزامی است")]
    [Display(Name = "نام محصول")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "نامک الزامی است")]
    [Display(Name = "نامک (Slug)")]
    public string Slug { get; set; } = string.Empty;

    [Display(Name = "توضیحات کوتاه")]
    public string? ShortDescription { get; set; }

    [Display(Name = "توضیحات کامل")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "قیمت الزامی است")]
    [Range(0, double.MaxValue, ErrorMessage = "قیمت نمی‌تواند منفی باشد")]
    [Display(Name = "قیمت (تومان)")]
    public decimal Price { get; set; }

    [Display(Name = "قیمت با تخفیف (اختیاری)")]
    public decimal? DiscountPrice { get; set; }

    [Required(ErrorMessage = "موجودی الزامی است")]
    [Display(Name = "موجودی انبار")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "انتخاب دسته‌بندی الزامی است")]
    [Display(Name = "دسته‌بندی")]
    public int CategoryId { get; set; }

    [Display(Name = "نمایش در پیشنهاد ویژه")]
    public bool IsFeatured { get; set; }

    [Display(Name = "فعال باشد؟")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "تصویر اصلی محصول")]
    public IFormFile? ImageFile { get; set; }

    public string? ExistingImagePath { get; set; }
}