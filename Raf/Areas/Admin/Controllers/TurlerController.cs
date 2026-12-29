using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Raf.Data;
using Raf.Models;

namespace Raf.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roller.Yonetici)]
public class TurlerController : Controller
{
    private readonly RafDbContext _context;

    public TurlerController(RafDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var turler = await _context.Turler
            .AsNoTracking()
            .Include(t => t.IcerikTurleri)
            .OrderBy(t => t.Ad)
            .ToListAsync();

        return View(turler);
    }

    public IActionResult Ekle() => View(new TurFormModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(TurFormModel form)
    {
        await AyniAdVarMiAsync(form.Ad);
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        _context.Turler.Add(new Tur { Ad = form.Ad.Trim() });
        await _context.SaveChangesAsync();

        TempData["Mesaj"] = "Tür eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var tur = await _context.Turler.FindAsync(id);
        return tur == null ? NotFound() : View(new TurFormModel { Ad = tur.Ad });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, TurFormModel form)
    {
        var tur = await _context.Turler.FindAsync(id);
        if (tur == null)
        {
            return NotFound();
        }

        await AyniAdVarMiAsync(form.Ad, id);
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        tur.Ad = form.Ad.Trim();
        await _context.SaveChangesAsync();

        TempData["Mesaj"] = "Tür güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var tur = await _context.Turler.FindAsync(id);
        if (tur == null)
        {
            return NotFound();
        }

        _context.Turler.Remove(tur);
        await _context.SaveChangesAsync();

        TempData["Mesaj"] = $"\"{tur.Ad}\" silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task AyniAdVarMiAsync(string? ad, int haricId = 0)
    {
        if (string.IsNullOrWhiteSpace(ad))
        {
            return;
        }

        var aranan = ad.Trim();
        var kucuk = aranan.ToLowerInvariant();

        if (await _context.Turler.AnyAsync(t => t.Id != haricId && (t.Ad == aranan || t.Ad.ToLower() == kucuk)))
        {
            ModelState.AddModelError(nameof(TurFormModel.Ad), "Bu adda bir tür zaten var.");
        }
    }
}
