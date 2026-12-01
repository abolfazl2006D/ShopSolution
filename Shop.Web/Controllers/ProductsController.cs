using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistence;
using Shop.Web.Models;

namespace Shop.Web.Controllers;

public class ProductsController : Controller
{
    private readonly AppDbContext _db;
    private const int PageSize = 9;

    public ProductsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(int? categoryId, string? q, int page = 1)
    {
        if (page < 1) page = 1;

        var query = _db.Products
            .Where(p => p.IsActive)
            .Include(p => p.Category)
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(p => p.Name.Contains(q) || p.ShortDescription!.Contains(q));

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);

        var products = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(p => new ProductVm
            {
                Id = p.Id,
                Name = p.Name,
                CategoryName = p.Category.Name,
                MainImagePath = p.MainImagePath,
                Price = p.Price,
                DiscountPrice = p.DiscountPrice,
                Stock = p.Stock
            })
            .ToListAsync();

        var vm = new ProductListViewModel
        {
            Products = products,
            Categories = await _db.Categories.Where(c => c.IsActive && c.ParentId == null)
                .Select(c => new CategoryVm { Id = c.Id, Name = c.Name }).ToListAsync(),
            CurrentCategoryId = categoryId,
            SearchQuery = q,
            CurrentPage = page,
            TotalPages = totalPages,
            TotalCount = totalCount
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .Include(p => p.Images)
            .Include(p => p.Attributes)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

        if (product == null) return NotFound();

        var related = await _db.Products
            .Where(p => p.IsActive && p.CategoryId == product.CategoryId && p.Id != id)
            .OrderByDescending(p => p.CreatedAt)
            .Take(4)
            .Select(p => new ProductVm
            {
                Id = p.Id,
                Name = p.Name,
                CategoryName = p.Category.Name,
                MainImagePath = p.MainImagePath,
                Price = p.Price,
                DiscountPrice = p.DiscountPrice,
                Stock = p.Stock
            })
            .ToListAsync();

        var vm = new ProductDetailsViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Slug = product.Slug,
            ShortDescription = product.ShortDescription,
            Description = product.Description,
            MainImagePath = product.MainImagePath,
            Price = product.Price,
            DiscountPrice = product.DiscountPrice,
            Stock = product.Stock,
            CategoryName = product.Category.Name,
            CategoryId = product.CategoryId,
            Gallery = product.Images.Select(i => new ProductImageVm { Id = i.Id, Path = i.Path }).ToList(),
            Attributes = product.Attributes.Select(a => new ProductAttributeVm { Key = a.Key, Value = a.Value }).ToList(),
            RelatedProducts = related
        };

        return View(vm);
    }

    public async Task<IActionResult> Search(string q)
    {
        return RedirectToAction(nameof(Index), new { q });
    }
}