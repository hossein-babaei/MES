using Microsoft.AspNetCore.Mvc;

namespace MES.Mvc.Controllers
{
    public class WorkflowController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
