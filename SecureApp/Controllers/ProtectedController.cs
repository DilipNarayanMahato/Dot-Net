using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace SecureApp.Controllers
{
    [Authorize] // Secures entire controller
    public class ProtectedController : Controller
    {
        private readonly ILogger<ProtectedController> _logger;

        public ProtectedController(ILogger<ProtectedController> logger)
        {
            _logger = logger;
        }

        public IActionResult Secret() => View(); // Only authorized users

        [AllowAnonymous]
        public IActionResult PublicInfo() => View(); // Anyone can access
    }
}
