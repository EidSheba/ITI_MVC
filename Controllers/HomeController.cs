// HomeController.cs
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ThirdTask.Models;

namespace ThirdTask.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        // Constructor 
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // Main landing page
        public IActionResult Index()
        {
            return View();
        }

        // Privacy policy page
        public IActionResult Privacy()
        {
            return View();
        }

        // Error handling page
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // Passing ErrorViewModel to the error view
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
