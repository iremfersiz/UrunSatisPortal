using Microsoft.AspNetCore.Mvc;

namespace UrunSatis.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class UsersController : Controller
{
    public IActionResult Index() => View();
}
