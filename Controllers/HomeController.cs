using Microsoft.AspNetCore.Mvc;
using FitLife.Services;
using FitLife.Models;

namespace FitLife.Controllers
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
            if (User.Identity?.IsAuthenticated == true)
            {
                var role = User.Claims.FirstOrDefault(c => c.Type == "Role")?.Value;
                if (role == "Admin")
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
                else
                {
                    return RedirectToAction("Dashboard", "Member");
                }
            }
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
