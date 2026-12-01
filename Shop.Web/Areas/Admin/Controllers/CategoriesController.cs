using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Entities;
using Shop.Infrastructure.Persistence;
using Shop.Web.Areas.Admin.Models;

namespace Shop.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly AppDbContext _db;
    public CategoriesController(AppDbContext db) => _db = db;

    // لیست دسته‌بندی‌ها
    public async Task<IActionResult> Index()
    {
        var categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        return View(categories);
    }

    // فرم ایجاد
    public async Task<IActionResult> Create()
    {
        ViewBag.Parents = await _db.Categories.ToListAsync();
        return View(new CategoryAdminViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryAdminViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Parents = await _db.Categories.ToListAsync();
            return View(model);
        }

        var category = new Category
        {
            Name = model.Name,
            Slug = model.Slug,
            IsActive = model.IsActive,
            ParentId = model.ParentId
        };

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        TempData["Success"] = "دسته‌بندی با موفقیت ایجاد شد.";
        return RedirectToAction(nameof(Index));
    }

    
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null) return NotFound();

        ViewBag.Parents = await _db.Categories.Where(c => c.Id != id).ToListAsync();

        var model = new CategoryAdminViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            IsActive = category.IsActive,
            ParentId = category.ParentId
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryAdminViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Parents = await _db.Categories.Where(c => c.Id != model.Id).ToListAsync();
            return View(model);
        }

        var category = await _db.Categories.FindAsync(model.Id);
        if (category == null) return NotFound();

        category.Name = model.Name;
        category.Slug = model.Slug;
        category.IsActive = model.IsActive;
        category.ParentId = model.ParentId;
        category.UpdatedAt = DateTime.Now;

        _db.Update(category);
        await _db.SaveChangesAsync();

        TempData["Success"] = "دسته‌بندی ویرایش شد.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null) return NotFound();
        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        TempData["Success"] = "دسته‌بندی حذف شد.";
        return RedirectToAction(nameof(Index));
    }
}