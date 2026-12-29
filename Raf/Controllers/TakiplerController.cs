using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Raf.Data;
using Raf.Models;

namespace Raf.Controllers;

[Authorize]
public class TakiplerController : Controller
{
    private readonly RafDbContext _context;
    private readonly UserManager<Kullanici> _userManager;

    public TakiplerController(RafDbContext context, UserManager<Kullanici> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TakipEt(string kullaniciAdi)
    {
        var kullanici = await _userManager.FindByNameAsync(kullaniciAdi ?? "");
        if (kullanici == null)
        {
            return NotFound();
        }

        var kendiId = _userManager.GetUserId(User)!;
        if (kullanici.Id == kendiId)
        {
            return BadRequest();
        }

        if (await _context.Takipler.FindAsync(kendiId, kullanici.Id) == null)
        {
            _context.Takipler.Add(new Takip { TakipEdenId = kendiId, TakipEdilenId = kullanici.Id });
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index", "Profil", new { kullaniciAdi = kullanici.UserName });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TakibiBirak(string kullaniciAdi)
    {
        var kullanici = await _userManager.FindByNameAsync(kullaniciAdi ?? "");
        if (kullanici == null)
        {
            return NotFound();
        }

        var takip = await _context.Takipler.FindAsync(_userManager.GetUserId(User), kullanici.Id);
        if (takip != null)
        {
            _context.Takipler.Remove(takip);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index", "Profil", new { kullaniciAdi = kullanici.UserName });
    }
}
