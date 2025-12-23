using lab_11.Models;
using Microsoft.AspNetCore.Mvc;


namespace SessionLoginApp.Controllers
{
    public class ProductsController : Controller
    {
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 101, Name = "Laptop", Price = 90000 },
            new Product { Id = 102, Name = "Smartphone", Price = 35000 },
            new Product { Id = 103, Name = "Tablet", Price = 25000 },
            new Product { Id = 104, Name = "Headphones", Price = 5000 },
        };

        public IActionResult Index()
        {
            // Check if user is logged in
            var username = HttpContext.Session.GetString("Username");
            ViewBag.Username = username;
            ViewBag.IsLoggedIn = !string.IsNullOrEmpty(username);

            return View(_products);
        }

        public IActionResult Details(int id, string name, decimal price)
        {
            // Check if user is logged in
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Home");
            }

            // Create product from query string parameters
            var product = new Product
            {
                Id = id,
                Name = name,
                Price = price
            };

            ViewBag.Username = username;
            return View(product);
        }

        [HttpPost]
        public IActionResult DetailsWithHidden()
        {
            // Check if user is logged in
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Home");
            }

            // Read from hidden fields
            var id = int.Parse(Request.Form["Id"]);
            var name = Request.Form["Name"];
            var price = decimal.Parse(Request.Form["Price"]);

            var product = new Product
            {
                Id = id,
                Name = name,
                Price = price
            };

            ViewBag.Username = username;
            return View("Details", product);
        }
    }
}