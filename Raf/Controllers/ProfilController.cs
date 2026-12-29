using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Raf.Data;
using Raf.Models;

namespace Raf.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
public class ProfilController : Controller
{
    private readonly RafDbContext _context;
    private readonly UserManager<Kullanici> _userManager;

    public ProfilController(RafDbContext context, UserManager<Kullanici> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet("/Profil/{kullaniciAdi}")]
    public async Task<IActionResult> Index(string kullaniciAdi)
    {
        var kullanici = await _userManager.FindByNameAsync(kullaniciAdi);
        if (kullanici == null)
        {
            return NotFound();
        }

        var kendiId = _userManager.GetUserId(User);
        var kendiProfiliMi = kullanici.Id == kendiId;

        var model = new ProfilModel
        {
            KullaniciAdi = kullanici.UserName!,
            KayitTarihi = kullanici.KayitTarihi,
            KendiProfiliMi = kendiProfiliMi,
            TakipciSayisi = await _context.Takipler.CountAsync(t => t.TakipEdilenId == kullanici.Id),
            TakipEdilenSayisi = await _context.Takipler.CountAsync(t => t.TakipEdenId == kullanici.Id),
            TakipEdiyorMu = await _context.Takipler
                .AnyAsync(t => t.TakipEdenId == kendiId && t.TakipEdilenId == kullanici.Id),
            Incelemeler = await _context.Incelemeler
                .AsNoTracking()
                .Include(i => i.Kullanici)
                .Include(i => i.Icerik)
                .Where(i => i.KullaniciId == kullanici.Id)
                .OrderByDescending(i => i.Tarih)
                .ToListAsync(),
            Listeler = await _context.Listeler
                .AsNoTracking()
                .Include(l => l.Kullanici)
                .Include(l => l.Ogeler)
                .Where(l => l.KullaniciId == kullanici.Id && (l.HerkeseAcik || kendiProfiliMi))
                .OrderByDescending(l => l.OlusturmaTarihi)
                .ToListAsync()
        };

        return View(model);
    }

    [HttpGet("/Profil/{kullaniciAdi}/Takipciler")]
    public async Task<IActionResult> Takipciler(string kullaniciAdi)
    {
        var kullanici = await _userManager.FindByNameAsync(kullaniciAdi);
        if (kullanici == null)
        {
            return NotFound();
        }

        return View("TakipListesi", new TakipListesiModel
        {
            KullaniciAdi = kullanici.UserName!,
            Baslik = "Takipçiler",
            KullaniciAdlari = await _context.Takipler
                .Where(t => t.TakipEdilenId == kullanici.Id)
                .OrderByDescending(t => t.Tarih)
                .Select(t => t.TakipEden.UserName!)
                .ToListAsync()
        });
    }

    [HttpGet("/Profil/{kullaniciAdi}/TakipEdilenler")]
    public async Task<IActionResult> TakipEdilenler(string kullaniciAdi)
    {
        var kullanici = await _userManager.FindByNameAsync(kullaniciAdi);
        if (kullanici == null)
        {
            return NotFound();
        }

        return View("TakipListesi", new TakipListesiModel
        {
            KullaniciAdi = kullanici.UserName!,
            Baslik = "Takip edilenler",
            KullaniciAdlari = await _context.Takipler
                .Where(t => t.TakipEdenId == kullanici.Id)
                .OrderByDescending(t => t.Tarih)
                .Select(t => t.TakipEdilen.UserName!)
                .ToListAsync()
        });
    }
}
