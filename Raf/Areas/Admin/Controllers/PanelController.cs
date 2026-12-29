using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Raf.Data;
using Raf.Models;

namespace Raf.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roller.Yonetici + "," + Roller.Moderator)]
public class PanelController : Controller
{
    private readonly RafDbContext _context;

    public PanelController(RafDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(new PanelModel
        {
            IcerikSayisi = await _context.Icerikler.CountAsync(),
            TurSayisi = await _context.Turler.CountAsync(),
            KullaniciSayisi = await _context.Users.CountAsync(),
            BekleyenRaporSayisi = await _context.Raporlar.CountAsync(r => r.Durum == RaporDurumu.Bekliyor)
        });
    }
}
