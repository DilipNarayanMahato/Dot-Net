using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SecureApp.Controllers
{
    [Authorize(Roles = "Admin")] // Only Admin role can access this controller
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View(); // Admin dashboard
        }
    }
}
