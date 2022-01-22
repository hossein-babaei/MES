using MES.Application.Library.Enums;
using MES.Application.Library.Extenstions;
using MES.Application.Library.Models;
using MES.Application.ViewModels;
using MES.Application.ViewModels.System;
using MES.Infra.Data.MongoClient.Services;
using MES.Infra.Data.MongoClient.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Mvc.Controllers
{
    public class LogMonitorController : Controller
    {
        private readonly IMemoryCache _memoryCache;
        private readonly LogMonitorService _logMonitorService;
        private readonly LogMonitorItemDetailService _logMonitorItemDetailService;
        private readonly string culture = CultureInfo.CurrentCulture.Name;

        public LogMonitorController(IMemoryCache memoryCache, LogMonitorService logMonitorService, LogMonitorItemDetailService logMonitorItemDetailService)
        {
            _memoryCache = memoryCache;
            _logMonitorService = logMonitorService;
            _logMonitorItemDetailService = logMonitorItemDetailService;
        }

        public async Task<IActionResult> Index(int? pageNumber, int? pageSize)
        {
            var data = await _logMonitorService.GetAsync(pageNumber ?? 1, pageSize ?? 30);

            var cachedUserProfileList = _memoryCache.Get<List<UserProfileModel>>(MemoryCacheIds.UserProfileList.ToString());
            var cachedRoute = _memoryCache.Get<List<SystemRouteWithFunctionViewModel>>(MemoryCacheIds.SecurityRouteWithFunction.ToString() + culture);

            var model = new LogMonitorViewModel
            {
                Data = new List<LogMonitorMasterViewModel>(),
                LastPage = data.LastPage,
                PageNumber = data.PageNumber,
                PageSize = data.PageSize,
                TotalItemCount = data.TotalItemCount
            };
            
            foreach (var item in data.Data)
            {
                var prop = item.Properties;
                var userProfile = cachedUserProfileList.SingleOrDefault(a => a.Id.Equals(prop.UserId));
                var logMonitorModel = new LogMonitorMasterViewModel
                {
                    ActionId = prop.ActionId,
                    EventType = prop.EventType.GetEnumValue<SystemLogEventType>(),
                    Id = item.Id,
                    UtcTimeStamp = item.UtcTimeStamp.ToLocalTime(),
                    UserId = prop.UserId,
                    Level = item.Level,
                    PropertyId = prop.Id,
                    RenderedMessage = item.RenderedMessage,
                    UserFullname = userProfile is null ? "Annonymous" : userProfile.Firstname + " " + userProfile.Lastname
                };

                var routeItem = cachedRoute.Where(a => a.Path is not null && a.Path.Equals(prop.Path)).FirstOrDefault();
                if (routeItem != null)
                {
                    logMonitorModel.FunctionId = routeItem.FunctionId ?? 0;
                    logMonitorModel.FunctionName = routeItem.FunctionName;
                    logMonitorModel.ModuleId = routeItem.ModuleId ?? 0;
                    logMonitorModel.ModuleName = routeItem.ModuleName;
                    logMonitorModel.SubModuleId = routeItem.SubModuleId ?? 0;
                    logMonitorModel.SubModuleName = routeItem.SubModuleName;
                }

                model.Data.Add(logMonitorModel);
            }

            ViewData["Data"] = model;
            return View();
        }

        //public async Task<IActionResult> LogDetail(string propertyId)
        //{
        //    var item = await _logMonitorItemDetailService.GetByPropertyIdAsync(propertyId);
        //    if (item is null) return NotFound();

        //}
    }
}
