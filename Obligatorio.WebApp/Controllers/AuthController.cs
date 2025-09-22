using Microsoft.AspNetCore.Mvc;

namespace Obligatorio.WebApp.Controllers;

public class AuthController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}