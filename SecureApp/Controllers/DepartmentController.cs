using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Policy = "DepartmentIT")]
public class DepartmentController : Controller
{
    public IActionResult ITOnly() => View();
}
