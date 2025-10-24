using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVCLearning.Models;

namespace MVCLearning.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewData["Message"] = "Welcome to the MVCLearning Demo App!";
            return View();
        }

        public IActionResult About()
        {
            ViewBag.Description = "This app demonstrates all core ASP.NET Core MVC concepts.";
            return View();
        }
    }
}
