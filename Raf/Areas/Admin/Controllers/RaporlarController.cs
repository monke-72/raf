using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Raf.Data;
using Raf.Models;

namespace Raf.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roller.Yonetici + "," + Roller.Moderator)]
public class RaporlarController : Controller
{
    private readonly RafDbContext _context;

    public RaporlarController(RafDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(RaporDurumu durum = RaporDurumu.Bekliyor)
    {
        var raporlar = await _context.Raporlar
            .AsNoTracking()
            .Include(r => r.Raporlayan)
            .Include(r => r.Inceleme).ThenInclude(i => i.Kullanici)
            .Include(r => r.Inceleme).ThenInclude(i => i.Icerik)
            .Where(r => r.Durum == durum)
            .OrderBy(r => r.Tarih)
            .ToListAsync();

        ViewData["Durum"] = durum;
        return View(raporlar);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IncelemeyiKaldir(int id)
    {
        var rapor = await _context.Raporlar
            .Include(r => r.Inceleme)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rapor == null)
        {
            return NotFound();
        }

        _context.Incelemeler.Remove(rapor.Inceleme);
        await _context.SaveChangesAsync();

        TempData["Mesaj"] = "İnceleme kaldırıldı.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Coz(int id)
    {
        var rapor = await _context.Raporlar.FindAsync(id);
        if (rapor == null)
        {
            return NotFound();
        }

        rapor.Durum = RaporDurumu.Cozuldu;
        await _context.SaveChangesAsync();

        TempData["Mesaj"] = "Rapor kapatıldı, inceleme yayında kaldı.";
        return RedirectToAction(nameof(Index));
    }
}
