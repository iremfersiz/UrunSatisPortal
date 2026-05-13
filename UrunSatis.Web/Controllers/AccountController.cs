using Microsoft.AspNetCore.Mvc;

namespace UrunSatis.Web.Controllers;

public class AccountController : Controller
{
    public IActionResult Login([FromQuery] string? returnUrl)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    public IActionResult Register() => View();
}
