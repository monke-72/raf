using Microsoft.AspNetCore.Mvc;

namespace Raf.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
public class HataController : Controller
{
    [Route("/Hata/{kod:int:range(400,599)}")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Index(int kod)
    {
        Response.StatusCode = kod;
        return View(kod);
    }
}
