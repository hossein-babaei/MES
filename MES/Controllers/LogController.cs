using MES.Infra.Data.MongoClient.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace MES.Mvc.Controllers
{
    public class LogController : Controller
    {
        private readonly LogMonitorService _logMonitorService;

        public LogController(LogMonitorService logMonitorService)
        {
            _logMonitorService = logMonitorService;
        }

        public async Task<IActionResult> Index(int? pageNumber, int? pageSize)
        {
            var data = await _logMonitorService.GetAsync(pageNumber ?? 1, pageSize ?? 25);
            return View();
        }
    }
}
