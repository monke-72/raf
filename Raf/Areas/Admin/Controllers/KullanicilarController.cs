using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Raf.Data;
using Raf.Models;

namespace Raf.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roller.Yonetici)]
public class KullanicilarController : Controller
{
    private static readonly string[] TumRoller = { Roller.Kullanici, Roller.Moderator, Roller.Yonetici };

    private readonly RafDbContext _context;
    private readonly UserManager<Kullanici> _userManager;

    public KullanicilarController(RafDbContext context, UserManager<Kullanici> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var kullanicilar = await _context.Users
            .OrderBy(k => k.UserName)
            .Select(k => new KullaniciSatiri
            {
                Id = k.Id,
                KullaniciAdi = k.UserName!,
                Email = k.Email!,
                KayitTarihi = k.KayitTarihi,
                Rol = (from kr in _context.UserRoles
                       join r in _context.Roles on kr.RoleId equals r.Id
                       where kr.UserId == k.Id
                       select r.Name).FirstOrDefault()
            })
            .ToListAsync();

        ViewData["Roller"] = TumRoller;
        ViewData["KendiId"] = _userManager.GetUserId(User);
        return View(kullanicilar);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RolDegistir(string id, string rol)
    {
        var kullanici = await _userManager.FindByIdAsync(id);
        if (kullanici == null || !TumRoller.Contains(rol))
        {
            return NotFound();
        }

        if (kullanici.Id == _userManager.GetUserId(User))
        {
            TempData["Hata"] = "Kendi rolünü değiştiremezsin.";
            return RedirectToAction(nameof(Index));
        }

        var eskiRoller = await _userManager.GetRolesAsync(kullanici);
        await _userManager.RemoveFromRolesAsync(kullanici, eskiRoller);
        await _userManager.AddToRoleAsync(kullanici, rol);

        TempData["Mesaj"] = $"{kullanici.UserName} artık {rol} rolünde.";
        return RedirectToAction(nameof(Index));
    }
}
