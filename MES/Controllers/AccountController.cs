using Microsoft.AspNetCore.Mvc;

namespace MES.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
    }
}
