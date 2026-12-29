using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Raf.Data;
using Raf.Models;

namespace Raf.Controllers;

[Authorize]
public class AkisController : Controller
{
    private const int IncelemeSiniri = 50;
    private const int OneriSiniri = 5;

    private readonly RafDbContext _context;
    private readonly UserManager<Kullanici> _userManager;

    public AkisController(RafDbContext context, UserManager<Kullanici> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var kendiId = _userManager.GetUserId(User);

        var incelemeler = await _context.Incelemeler
            .AsNoTracking()
            .Include(i => i.Kullanici)
            .Include(i => i.Icerik)
            .Where(i => i.Kullanici.Takipcileri.Any(t => t.TakipEdenId == kendiId))
            .OrderByDescending(i => i.Tarih)
            .Take(IncelemeSiniri)
            .ToListAsync();

        var oneriler = await _context.Users
            .Where(k => k.Id != kendiId
                        && k.Incelemeler.Any()
                        && !k.Takipcileri.Any(t => t.TakipEdenId == kendiId))
            .OrderByDescending(k => k.Incelemeler.Count)
            .Take(OneriSiniri)
            .Select(k => k.UserName!)
            .ToListAsync();

        return View(new AkisModel { Incelemeler = incelemeler, Oneriler = oneriler });
    }
}
