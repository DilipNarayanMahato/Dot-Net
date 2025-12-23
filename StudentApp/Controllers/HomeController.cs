using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StudentApp.Models;

namespace StudentApp.Controllers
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
            ViewBag.Message = "Welcome to Student Management System";
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult ProductDetails()
        {
            var product = new Product
            {
                Id = 202,
                Name = "Laptop",
                Price = 105000m
            };

            return View(product);
        }
        [HttpGet]
        public IActionResult UserForm()
        {
            return View();
        }

        [HttpPost]
        public IActionResult UserForm(User user)
        {
            if (ModelState.IsValid)
            {
                return View("UserDetails", user);
            }
            return View(user);
        }

        public IActionResult UserDetails(User user)
        {
            return View(user);
        }
    }
}
