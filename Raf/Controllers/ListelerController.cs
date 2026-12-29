using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Raf.Data;
using Raf.Models;

namespace Raf.Controllers;

[Authorize]
public class ListelerController : Controller
{
    private readonly RafDbContext _context;
    private readonly UserManager<Kullanici> _userManager;

    public ListelerController(RafDbContext context, UserManager<Kullanici> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var listeler = await _context.Listeler
            .AsNoTracking()
            .Include(l => l.Kullanici)
            .Include(l => l.Ogeler)
            .Where(l => l.HerkeseAcik)
            .OrderByDescending(l => l.OlusturmaTarihi)
            .ToListAsync();

        return View(listeler);
    }

    public async Task<IActionResult> Listelerim()
    {
        var kullaniciId = _userManager.GetUserId(User);

        var listeler = await _context.Listeler
            .AsNoTracking()
            .Include(l => l.Kullanici)
            .Include(l => l.Ogeler)
            .Where(l => l.KullaniciId == kullaniciId)
            .OrderByDescending(l => l.OlusturmaTarihi)
            .ToListAsync();

        return View(listeler);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Detay(int id)
    {
        var liste = await _context.Listeler
            .AsNoTracking()
            .Include(l => l.Kullanici)
            .Include(l => l.Ogeler)
                .ThenInclude(o => o.Icerik)
            .FirstOrDefaultAsync(l => l.Id == id);

        var sahibiMi = liste != null && liste.KullaniciId == _userManager.GetUserId(User);

        if (liste == null || (!liste.HerkeseAcik && !sahibiMi))
        {
            return NotFound();
        }

        return View(new ListeDetayModel
        {
            Liste = liste,
            Ogeler = liste.Ogeler.OrderBy(o => o.Sira).ToList(),
            SahibiMi = sahibiMi
        });
    }

    public IActionResult Olustur() => View(new ListeFormModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Olustur(ListeFormModel form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var liste = new Liste
        {
            KullaniciId = _userManager.GetUserId(User)!,
            Ad = form.Ad.Trim(),
            Aciklama = form.Aciklama?.Trim(),
            HerkeseAcik = form.HerkeseAcik
        };

        _context.Listeler.Add(liste);
        await _context.SaveChangesAsync();

        TempData["Mesaj"] = "Liste oluşturuldu.";
        return RedirectToAction(nameof(Detay), new { id = liste.Id });
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var liste = await KendiListemAsync(id);
        if (liste == null)
        {
            return NotFound();
        }

        return View(new ListeFormModel
        {
            Ad = liste.Ad,
            Aciklama = liste.Aciklama,
            HerkeseAcik = liste.HerkeseAcik
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, ListeFormModel form)
    {
        var liste = await KendiListemAsync(id);
        if (liste == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(form);
        }

        liste.Ad = form.Ad.Trim();
        liste.Aciklama = form.Aciklama?.Trim();
        liste.HerkeseAcik = form.HerkeseAcik;
        await _context.SaveChangesAsync();

        TempData["Mesaj"] = "Liste güncellendi.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var liste = await KendiListemAsync(id);
        if (liste == null)
        {
            return NotFound();
        }

        _context.Listeler.Remove(liste);
        await _context.SaveChangesAsync();

        TempData["Mesaj"] = "Liste silindi.";
        return RedirectToAction(nameof(Listelerim));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IcerikEkle(int listeId, int icerikId)
    {
        var liste = await KendiListemAsync(listeId);
        if (liste == null || !await _context.Icerikler.AnyAsync(i => i.Id == icerikId))
        {
            return NotFound();
        }

        if (liste.Ogeler.Any(o => o.IcerikId == icerikId))
        {
            TempData["Hata"] = "Bu içerik zaten listede.";
            return RedirectToAction("Detay", "Icerikler", new { id = icerikId });
        }

        var sonSira = liste.Ogeler.Count > 0 ? liste.Ogeler.Max(o => o.Sira) : 0;
        liste.Ogeler.Add(new ListeOgesi { IcerikId = icerikId, Sira = sonSira + 1 });
        await _context.SaveChangesAsync();

        TempData["Mesaj"] = $"\"{liste.Ad}\" listesine eklendi.";
        return RedirectToAction("Detay", "Icerikler", new { id = icerikId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IcerikCikar(int listeId, int icerikId)
    {
        var liste = await KendiListemAsync(listeId);
        var oge = liste?.Ogeler.FirstOrDefault(o => o.IcerikId == icerikId);
        if (oge == null)
        {
            return NotFound();
        }

        _context.ListeOgeleri.Remove(oge);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Detay), new { id = listeId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tasi(int listeId, int icerikId, bool yukari)
    {
        var liste = await KendiListemAsync(listeId);
        var oge = liste?.Ogeler.FirstOrDefault(o => o.IcerikId == icerikId);
        if (liste == null || oge == null)
        {
            return NotFound();
        }

        var komsu = yukari
            ? liste.Ogeler.Where(o => o.Sira < oge.Sira).MaxBy(o => o.Sira)
            : liste.Ogeler.Where(o => o.Sira > oge.Sira).MinBy(o => o.Sira);

        if (komsu != null)
        {
            (oge.Sira, komsu.Sira) = (komsu.Sira, oge.Sira);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Detay), new { id = listeId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NotKaydet(int listeId, int icerikId, string? not)
    {
        var liste = await KendiListemAsync(listeId);
        var oge = liste?.Ogeler.FirstOrDefault(o => o.IcerikId == icerikId);
        if (oge == null)
        {
            return NotFound();
        }

        if (not?.Length > 300)
        {
            TempData["Hata"] = "Not en fazla 300 karakter olabilir.";
            return RedirectToAction(nameof(Detay), new { id = listeId });
        }

        oge.Not = string.IsNullOrWhiteSpace(not) ? null : not.Trim();
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Detay), new { id = listeId });
    }

    private async Task<Liste?> KendiListemAsync(int id)
    {
        var kullaniciId = _userManager.GetUserId(User);

        return await _context.Listeler
            .Include(l => l.Ogeler)
            .FirstOrDefaultAsync(l => l.Id == id && l.KullaniciId == kullaniciId);
    }
}
