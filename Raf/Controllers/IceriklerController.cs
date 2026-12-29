using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Raf.Data;
using Raf.Models;

namespace Raf.Controllers;

public class IceriklerController : Controller
{
    private const int SayfaBoyutu = 12;

    private readonly RafDbContext _context;
    private readonly UserManager<Kullanici> _userManager;

    public IceriklerController(RafDbContext context, UserManager<Kullanici> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(KatalogFiltresi filtre)
    {
        var sorgu = Filtrele(_context.Icerikler.AsNoTracking(), filtre);

        var toplamSayi = await sorgu.CountAsync();
        var toplamSayfa = Math.Max(1, (int)Math.Ceiling(toplamSayi / (double)SayfaBoyutu));
        filtre.Sayfa = Math.Clamp(filtre.Sayfa, 1, toplamSayfa);

        sorgu = filtre.Sirala switch
        {
            Siralama.Yeni => sorgu.OrderByDescending(i => i.CikisYili ?? 0).ThenBy(i => i.Baslik).ThenBy(i => i.Id),
            Siralama.Puan => sorgu.OrderByDescending(i => i.Incelemeler.Average(r => (double?)r.Puan) ?? 0).ThenBy(i => i.Baslik).ThenBy(i => i.Id),
            _ => sorgu.OrderBy(i => i.Baslik).ThenBy(i => i.Id)
        };

        var satirlar = await sorgu
            .Skip((filtre.Sayfa - 1) * SayfaBoyutu)
            .Take(SayfaBoyutu)
            .Select(i => new KatalogSatiri
            {
                Icerik = i,
                OrtalamaPuan = i.Incelemeler.Average(r => (double?)r.Puan)
            })
            .ToListAsync();

        return View(new KatalogModel
        {
            Filtre = filtre,
            Satirlar = satirlar,
            Turler = await _context.Turler.AsNoTracking().OrderBy(t => t.Ad).ToListAsync(),
            ToplamSayi = toplamSayi,
            ToplamSayfa = toplamSayfa
        });
    }

    public async Task<IActionResult> Detay(int id)
    {
        var icerik = await _context.Icerikler
            .AsNoTracking()
            .Include(i => i.IcerikTurleri)
                .ThenInclude(it => it.Tur)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (icerik == null)
        {
            return NotFound();
        }

        var incelemeler = await _context.Incelemeler
            .AsNoTracking()
            .Include(i => i.Kullanici)
            .Where(i => i.IcerikId == id)
            .OrderByDescending(i => i.Tarih)
            .ToListAsync();

        var model = new IcerikDetayModel
        {
            Icerik = icerik,
            Incelemeler = incelemeler,
            OrtalamaPuan = incelemeler.Count > 0 ? incelemeler.Average(i => i.Puan) : null,
            Form = new IncelemeFormModel { IcerikId = id }
        };

        var kullaniciId = _userManager.GetUserId(User);
        var kendiIncelemesi = incelemeler.FirstOrDefault(i => i.KullaniciId == kullaniciId);
        if (kendiIncelemesi != null)
        {
            model.KendiIncelemesiVar = true;
            model.Form.Puan = kendiIncelemesi.Puan;
            model.Form.Metin = kendiIncelemesi.Metin;
        }

        if (kullaniciId != null)
        {
            model.Listelerim = await _context.Listeler
                .AsNoTracking()
                .Include(l => l.Ogeler)
                .Where(l => l.KullaniciId == kullaniciId)
                .OrderBy(l => l.Ad)
                .ToListAsync();
        }

        return View(model);
    }

    private static IQueryable<Icerik> Filtrele(IQueryable<Icerik> sorgu, KatalogFiltresi filtre)
    {
        if (!string.IsNullOrWhiteSpace(filtre.Ara))
        {
            var aranan = filtre.Ara.Trim()
                .Replace("İ", "i").Replace("I", "i").Replace("ı", "i")
                .ToLowerInvariant();

            sorgu = sorgu.Where(i => i.Baslik
                .Replace("İ", "i").Replace("I", "i").Replace("ı", "i")
                .ToLower()
                .Contains(aranan));
        }

        if (filtre.Tur.HasValue)
        {
            sorgu = sorgu.Where(i => i.MedyaTuru == filtre.Tur);
        }

        if (filtre.TurId.HasValue)
        {
            sorgu = sorgu.Where(i => i.IcerikTurleri.Any(it => it.TurId == filtre.TurId));
        }

        if (filtre.YilMin.HasValue)
        {
            sorgu = sorgu.Where(i => i.CikisYili >= filtre.YilMin);
        }

        if (filtre.YilMax.HasValue)
        {
            sorgu = sorgu.Where(i => i.CikisYili <= filtre.YilMax);
        }

        if (filtre.MinPuan.HasValue)
        {
            sorgu = sorgu.Where(i => i.Incelemeler.Average(r => (double?)r.Puan) >= filtre.MinPuan);
        }

        return sorgu;
    }
}
