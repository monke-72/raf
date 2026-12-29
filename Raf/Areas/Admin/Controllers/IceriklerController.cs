using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Raf.Data;
using Raf.Models;

namespace Raf.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roller.Yonetici)]
public class IceriklerController : Controller
{
    private readonly RafDbContext _context;

    public IceriklerController(RafDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var icerikler = await _context.Icerikler
            .AsNoTracking()
            .OrderBy(i => i.Baslik)
            .ToListAsync();

        return View(icerikler);
    }

    public async Task<IActionResult> Ekle()
    {
        await TurleriYukleAsync();
        return View(new IcerikFormModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(IcerikFormModel form)
    {
        if (!ModelState.IsValid)
        {
            await TurleriYukleAsync();
            return View(form);
        }

        var icerik = new Icerik();
        await FormuAktarAsync(form, icerik);

        _context.Icerikler.Add(icerik);
        await _context.SaveChangesAsync();

        TempData["Mesaj"] = "İçerik eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var icerik = await _context.Icerikler
            .AsNoTracking()
            .Include(i => i.IcerikTurleri)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (icerik == null)
        {
            return NotFound();
        }

        await TurleriYukleAsync();
        return View(new IcerikFormModel
        {
            Baslik = icerik.Baslik,
            MedyaTuru = icerik.MedyaTuru,
            CikisYili = icerik.CikisYili,
            Aciklama = icerik.Aciklama,
            GorselUrl = icerik.GorselUrl,
            TurIdler = icerik.IcerikTurleri.Select(it => it.TurId).ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, IcerikFormModel form)
    {
        var icerik = await _context.Icerikler
            .Include(i => i.IcerikTurleri)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (icerik == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await TurleriYukleAsync();
            return View(form);
        }

        await FormuAktarAsync(form, icerik);
        await _context.SaveChangesAsync();

        TempData["Mesaj"] = "İçerik güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var icerik = await _context.Icerikler.FindAsync(id);
        if (icerik == null)
        {
            return NotFound();
        }

        _context.Icerikler.Remove(icerik);
        await _context.SaveChangesAsync();

        TempData["Mesaj"] = $"\"{icerik.Baslik}\" silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task TurleriYukleAsync()
    {
        ViewData["Turler"] = await _context.Turler
            .AsNoTracking()
            .OrderBy(t => t.Ad)
            .ToListAsync();
    }

    private async Task FormuAktarAsync(IcerikFormModel form, Icerik icerik)
    {
        icerik.Baslik = form.Baslik.Trim();
        icerik.MedyaTuru = form.MedyaTuru;
        icerik.CikisYili = form.CikisYili;
        icerik.Aciklama = form.Aciklama?.Trim();
        icerik.GorselUrl = form.GorselUrl;

        var turIdler = await _context.Turler
            .Where(t => form.TurIdler.Contains(t.Id))
            .Select(t => t.Id)
            .ToListAsync();

        foreach (var kaldirilan in icerik.IcerikTurleri.Where(it => !turIdler.Contains(it.TurId)).ToList())
        {
            icerik.IcerikTurleri.Remove(kaldirilan);
        }

        foreach (var turId in turIdler.Where(t => icerik.IcerikTurleri.All(it => it.TurId != t)))
        {
            icerik.IcerikTurleri.Add(new IcerikTuru { TurId = turId });
        }
    }
}
