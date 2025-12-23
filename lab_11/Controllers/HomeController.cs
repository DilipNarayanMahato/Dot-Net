using Microsoft.AspNetCore.Mvc;
using lab_11.Models;

namespace lab_11.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Read username from session
            ViewBag.Username = HttpContext.Session.GetString("Username");
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            // Check if "remember me" cookie exists
            if (Request.Cookies.ContainsKey("RememberedUser"))
            {
                ViewBag.RememberedUser = Request.Cookies["RememberedUser"];
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (ModelState.IsValid)
            {
                // Store username in session
                HttpContext.Session.SetString("Username", model.Username);

                // Handle "remember me" cookie
                if (model.RememberMe)
                {
                    var cookieOptions = new CookieOptions
                    {
                        Expires = DateTime.Now.AddDays(30),
                        HttpOnly = true,
                        IsEssential = true
                    };
                    Response.Cookies.Append("RememberedUser", model.Username, cookieOptions);
                }
                else
                {
                    Response.Cookies.Delete("RememberedUser");
                }

                return RedirectToAction("Index");
            }
            return View(model);
        }

        public IActionResult Logout()
        {
            // Clear session and cookies
            HttpContext.Session.Clear();
            Response.Cookies.Delete("RememberedUser");
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Feedback()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Feedback(FeedbackModel model)
        {
            if (ModelState.IsValid)
            {
                // Store feedback confirmation in TempData (one-time message)
                TempData["FeedbackConfirmation"] = "Thank you for your feedback!";
                return RedirectToAction("FeedbackConfirmation");
            }
            return View(model);
        }

        public IActionResult FeedbackConfirmation()
        {
            return View();
        }

        public IActionResult HttpContextDemo()
        {
            var contextInfo = new
            {
                Method = HttpContext.Request.Method,
                Path = HttpContext.Request.Path,
                QueryString = HttpContext.Request.QueryString.ToString(),
                Cookies = HttpContext.Request.Cookies.ToDictionary(c => c.Key, c => c.Value)
            };

            ViewBag.ContextInfo = contextInfo;
            return View();
        }

        public IActionResult CookieDemo()
        {
            // Read all cookies
            var cookies = HttpContext.Request.Cookies.ToDictionary(c => c.Key, c => c.Value);
            ViewBag.Cookies = cookies;
            return View();
        }

        [HttpPost]
        public IActionResult SetCookie(string key, string value, int? expiryDays)
        {
            var options = new CookieOptions
            {
                HttpOnly = true,
                IsEssential = true
            };

            if (expiryDays.HasValue)
            {
                options.Expires = DateTime.Now.AddDays(expiryDays.Value);
            }

            Response.Cookies.Append(key, value, options);
            return RedirectToAction("CookieDemo");
        }

        [HttpPost]
        public IActionResult DeleteCookie(string key)
        {
            Response.Cookies.Delete(key);
            return RedirectToAction("CookieDemo");
        }
    }
}