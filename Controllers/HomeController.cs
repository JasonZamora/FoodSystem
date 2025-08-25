using FoodSystem.Models;
using FoodSystem.Permiso;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using FoodSystem.Permiso;

namespace FoodSystem.Controllers
{
    [Session]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewData["Nombre"] = HttpContext.Session.GetString("Nombre");
            ViewData["Apellido"] = HttpContext.Session.GetString("Apellido");
            ViewData["Correo"] = HttpContext.Session.GetString("Correo");
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Remove("Correo");        
            HttpContext.Session.Remove("Contraseña");    

            return RedirectToAction("Index", "Home");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
