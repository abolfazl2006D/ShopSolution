using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Entities;
using Shop.Infrastructure.Persistence;
using Shop.Infrastructure.Services;
using Shop.Web.Areas.Admin.Models;

namespace Shop.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProductsController : Controller
{
    private readonly AppDbContext _db;
    private readonly FileService _fileService;

    public ProductsController(AppDbContext db, FileService fileService)
    {
        _db = db;
        _fileService = fileService;
    }

    //  محصولات
    public async Task<IActionResult> Index()
    {
        var products = await _db.Products
            .Include(p => p.Category)
            .OrderByDescending(p => p.Id)
            .ToListAsync();
        return View(products);
    }

    // فرم 
    public async Task<IActionResult> Create()
    {
        await PopulateCategoriesDropDown();
        return View(new ProductAdminViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
   
    public async Task<IActionResult> Create(ProductAdminViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesDropDown();
            return View(model);
        }

        string? imagePath = null;
        if (model.ImageFile != null)
        {
            imagePath = await _fileService.UploadImageAsync(model.ImageFile);
        }

        var product = new Product
        {
            Name = model.Name,
            Slug = model.Slug,
            ShortDescription = model.ShortDescription,
            Description = model.Description,
            Price = model.Price,
            DiscountPrice = model.DiscountPrice,
            Stock = model.Stock,
            CategoryId = model.CategoryId,
            IsFeatured = model.IsFeatured,
            IsActive = model.IsActive,
            MainImagePath = imagePath
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        TempData["Success"] = "محصول با موفقیت اضافه شد.";
        return RedirectToAction(nameof(Index));
    }

    
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        await PopulateCategoriesDropDown(product.CategoryId);

        var model = new ProductAdminViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Slug = product.Slug,
            ShortDescription = product.ShortDescription,
            Description = product.Description,
            Price = product.Price,
            DiscountPrice = product.DiscountPrice,
            Stock = product.Stock,
            CategoryId = product.CategoryId,
            IsFeatured = product.IsFeatured,
            IsActive = product.IsActive,
            ExistingImagePath = product.MainImagePath
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductAdminViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesDropDown(model.CategoryId);
            return View(model);
        }

        var product = await _db.Products.FindAsync(model.Id);
        if (product == null) return NotFound();

        if (model.ImageFile != null)
        {
            _fileService.DeleteImage(product.MainImagePath);
            product.MainImagePath = await _fileService.UploadImageAsync(model.ImageFile);
        }

        product.Name = model.Name;
        product.Slug = model.Slug;
        product.ShortDescription = model.ShortDescription;
        product.Description = model.Description;
        product.Price = model.Price;
        product.DiscountPrice = model.DiscountPrice;
        product.Stock = model.Stock;
        product.CategoryId = model.CategoryId;
        product.IsFeatured = model.IsFeatured;
        product.IsActive = model.IsActive;
        product.UpdatedAt = DateTime.Now;

        _db.Products.Update(product);
        await _db.SaveChangesAsync();

        TempData["Success"] = "محصول ویرایش شد.";
        return RedirectToAction(nameof(Index));
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        _fileService.DeleteImage(product.MainImagePath);
        _db.Products.Remove(product);
        await _db.SaveChangesAsync();

        TempData["Success"] = "محصول حذف شد.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCategoriesDropDown(object? selected = null)
    {
        var categories = await _db.Categories.Where(c => c.IsActive).ToListAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", selected);
    }
}