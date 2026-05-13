using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UrunSatis.Web.Models;

namespace UrunSatis.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();

    public IActionResult Cart() => View();

    public IActionResult MyOrders() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
