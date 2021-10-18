using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace MES.Mvc.Controllers
{
    public class WorkflowController : Controller
    {

        public async Task<IActionResult> Index()
        {
            return View();
        }
    }
}
