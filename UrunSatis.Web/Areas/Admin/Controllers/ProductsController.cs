using Microsoft.AspNetCore.Mvc;

namespace UrunSatis.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class ProductsController : Controller
{
    public IActionResult Index() => View();
}
