using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistence;
using Shop.Web.Models;

namespace Shop.Web.Controllers;


public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new HomeViewModel
        {
            Categories = await _db.Categories
                .Where(c => c.IsActive && c.ParentId == null)
                .OrderBy(c => c.Name)
                .Select(c => new CategoryVm { Id = c.Id, Name = c.Name })
                .Take(6)
                .ToListAsync(),

            FeaturedProducts = await _db.Products
                .Where(p => p.IsActive && p.IsFeatured)
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreatedAt)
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
                .Take(8)
                .ToListAsync(),

            NewestProducts = await _db.Products
                .Where(p => p.IsActive)
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreatedAt)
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
                .Take(8)
                .ToListAsync()
        };

        return View(vm);
    }

    public IActionResult Contact() => View();

    [ResponseCache(Duration = 0, NoStore = true)]
    public IActionResult Error() => View();
}