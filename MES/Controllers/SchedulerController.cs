using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MES.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Controllers
{
    public class SchedulerController : Controller
    {
        private readonly ApplicationDbContext db;

        public SchedulerController(ApplicationDbContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            return RedirectToActionPermanent(nameof(SchedulerAction));
        }

        public IActionResult SchedulerAction()
        {
            return View();
        }

        public async Task<IActionResult> SchedulerAction_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(await db.SchedulerAction.AsNoTracking().OrderByDescending(a => a.Id).ToDataSourceResultAsync(request));
        }

        [HttpGet]
        public IActionResult CreateScheduler()
        {
            return View("/Views/Scheduler/Create/Scheduler.cshtml");
        }
    }
}
