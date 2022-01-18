using MES.Infra.Data.MongoClient.Services;
using MES.Infra.Data.MongoClient.ViewModels;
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

            var model = new LogMonitorViewModel
            {
                LastPage = data.LastPage,
                PageNumber = data.PageNumber,
                PageSize = data.PageSize,
                TotalItemCount = data.TotalItemCount
            };

            foreach (var item in data.Data)
            {
                var prop = item.Properties;

                model.Data.Add(new LogMonitorMasterViewModel
                {
                    ActionId = prop.ActionId,
                    EventType = prop.EventType,
                    Id = item.Id,
                    UtcTimeStamp = item.UtcTimeStamp,
                    UserId = prop.UserId,
                    Level = item.Level,
                    PropertyId = prop.Id,
                    RenderedMessage = item.RenderedMessage
                })
            }

            return View();
        }
    }
}
