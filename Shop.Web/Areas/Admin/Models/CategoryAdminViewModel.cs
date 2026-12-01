using System.ComponentModel.DataAnnotations;

namespace Shop.Web.Areas.Admin.Models;

public class CategoryAdminViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "نام دسته‌بندی الزامی است")]
    [Display(Name = "نام دسته‌بندی")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "نامک (Slug) الزامی است")]
    [Display(Name = "نامک (انگلیسی)")]
    public string Slug { get; set; } = string.Empty;

    [Display(Name = "فعال باشد؟")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "دسته‌بندی والد")]
    public int? ParentId { get; set; }
}