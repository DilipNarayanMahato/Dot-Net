using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class InterestController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Calculate(InterestCalculator model)
        {
            if (ModelState.IsValid)
            {
                model.Calculate();
                return View("Result", model);
            }
            return View("Index", model);
        }

        public IActionResult Result(InterestCalculator model)
        {
            return View(model);
        }
    }
}

