using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Entities;
using Shop.Infrastructure.Persistence;
using Shop.Web.Areas.Admin.Models;

namespace Shop.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly AppDbContext _db;

    public UsersController(UserManager<AppUser> userManager, AppDbContext db)
    {
        _userManager = userManager;
        _db = db;
    }

    // لیست 
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.ToListAsync();
        var orderCounts = await _db.Orders
            .GroupBy(o => o.UserId)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.UserId, x => x.Count);

        var rows = new List<UserRow>();
        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            rows.Add(new UserRow
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? "",
                PhoneNumber = u.PhoneNumber,
                RegisteredAt = u.RegisteredAt,
                OrderCount = orderCounts.TryGetValue(u.Id, out var c) ? c : 0,
                Roles = roles.ToList()
            });
        }

        return View(new UserListViewModel { Users = rows.OrderByDescending(u => u.RegisteredAt).ToList() });
    }

    // جزئیات 
    public async Task<IActionResult> Details(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var roles = await _userManager.GetRolesAsync(user);
        var orders = await _db.Orders
            .Where(o => o.UserId == id)
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        ViewBag.Roles = roles.ToList();
        ViewBag.Orders = orders;
        return View(user);
    }

    
    [HttpGet]
    public async Task<IActionResult> ChargeWallet(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var vm = new WalletChargeViewModel
        {
            UserId = user.Id,
            UserEmail = user.Email ?? "",
            CurrentBalance = user.WalletBalance
        };
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> ChargeWallet(WalletChargeViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var u = await _userManager.FindByIdAsync(model.UserId);
            if (u == null) return NotFound();
            model.UserEmail = u.Email ?? "";
            model.CurrentBalance = u.WalletBalance;
            return View(model);
        }

        var user = await _userManager.FindByIdAsync(model.UserId);
        if (user == null) return NotFound();

        user.WalletBalance += model.Amount;
        await _userManager.UpdateAsync(user);

        TempData["Success"] = $"کیف پول {user.Email} به مبلغ {model.Amount:N0} تومان شارژ شد.";
        return RedirectToAction(nameof(Details), new { id = model.UserId });
    }

    // اضافه کردن ادمین
    [HttpPost]
    public async Task<IActionResult> ToggleRole(string id, string role)
    {
        if (role != "Admin" && role != "Customer")
            return BadRequest();

        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var currentUserId = _userManager.GetUserId(User);
        if (user.Id == currentUserId && role == "Admin")
        {
            TempData["Error"] = "نمی‌توانید نقش ادمین خودتان را تغییر دهید.";
            return RedirectToAction(nameof(Index));
        }

        if (await _userManager.IsInRoleAsync(user, role))
        {
            await _userManager.RemoveFromRoleAsync(user, role);
            TempData["Success"] = $"نقش {role} از کاربر گرفته شد.";
        }
        else
        {
            await _userManager.AddToRoleAsync(user, role);
            TempData["Success"] = $"نقش {role} به کاربر داده شد.";
        }

        return RedirectToAction(nameof(Index));
    }
}