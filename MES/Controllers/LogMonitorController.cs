using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Application.Library.Extenstions;
using MES.Application.Library.Models;
using MES.Application.ViewModels;
using MES.Application.ViewModels.System;
using MES.Domain.Base.Interfaces;
using MES.Hubs;
using MES.Infra.Data.MongoClient.Models;
using MES.Infra.Data.MongoClient.Services;
using MES.Infra.Data.MongoClient.ViewModels;
using MES.Mvc.Helpers;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Mvc.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class LogMonitorController : BaseController
    {
        private readonly IMemoryCache _memoryCache;
        private readonly LogMonitorService _logMonitorService;
        private readonly LogMonitorItemDetailService _logMonitorItemDetailService;

        public LogMonitorController(IUnitOfWork unitOfWork, IHubContext<SystemHub> systemHub, IStringLocalizer<MessageResource> localizer, IMemoryCache memoryCache, LogMonitorService logMonitorService, LogMonitorItemDetailService logMonitorItemDetailService)
        : base(unitOfWork, systemHub, localizer)
        {
            _memoryCache = memoryCache;
            _logMonitorService = logMonitorService;
            _logMonitorItemDetailService = logMonitorItemDetailService;
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Log Monitor")]
        [ActionFunction("System Log")]
        public async Task<IActionResult> Index(int? pageNumber, int? pageSize)
        {
            var data = await _logMonitorService.GetAsync(pageNumber ?? 1, pageSize ?? 30);

            //var cachedUserProfileList = _memoryCache.Get<List<UserProfileModel>>(MemoryCacheIds.UserProfileList.ToString());
            //var cachedRoute = _memoryCache.Get<List<SystemRouteWithFunctionModel>>(MemoryCacheIds.SecurityRouteWithFunction.ToString() + culture);

            //var model = new LogMonitorViewModel
            //{
            //    Data = new List<LogMonitorMasterViewModel>(),
            //    LastPage = data.LastPage,
            //    PageNumber = data.PageNumber,
            //    PageSize = data.PageSize,
            //    TotalItemCount = data.TotalItemCount
            //};
            
            //foreach (var item in data.Data)
            //{
            //    var prop = item.Properties;
            //    var userProfile = cachedUserProfileList.SingleOrDefault(a => a.Id.Equals(prop.UserId));
            //    var logMonitorModel = new LogMonitorMasterViewModel
            //    {
            //        ActionId = prop.ActionId,
            //        EventType = prop.EventType.GetEnumValue<SystemLogEventType>(),
            //        Id = item.Id,
            //        UtcTimeStamp = item.UtcTimeStamp.ToLocalTime(),
            //        UserId = prop.UserId,
            //        Level = item.Level,
            //        RenderedMessage = item.RenderedMessage,
            //        UserFullname = userProfile is null ? "Annonymous" : userProfile.Firstname + " " + userProfile.Lastname
            //    };

            //    var routeItem = cachedRoute.Where(a => a.Path is not null && a.Path.Equals(prop.Path)).FirstOrDefault();
            //    if (routeItem != null)
            //    {
            //        logMonitorModel.FunctionId = routeItem.FunctionId ?? 0;
            //        logMonitorModel.FunctionName = routeItem.FunctionName;
            //        logMonitorModel.ModuleId = routeItem.ModuleId ?? 0;
            //        logMonitorModel.ModuleName = routeItem.ModuleName;
            //        logMonitorModel.SubModuleId = routeItem.SubModuleId ?? 0;
            //        logMonitorModel.SubModuleName = routeItem.SubModuleName;
            //    }

            //    model.Data.Add(logMonitorModel);
            //}

            ViewData["Data"] = data;
            return View();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Log Monitor Item Detail")]
        [ActionFunction("System Log")]
        public async Task<IActionResult> LogDetail(string id)
        {
            var item = await _logMonitorItemDetailService.GetAsync(id);
            if (item is null) return NotFound();

            var prop = item.Properties;

            var cachedUserProfileList = _memoryCache.Get<List<UserProfileModel>>(MemoryCacheIds.UserProfileList.ToString());
            var userProfile = cachedUserProfileList.SingleOrDefault(a => a.Id.Equals(prop.UserId));

            return PartialView("_LogDetail", new LogMonitorDetailViewModel 
            {
                ActionDisplayName = prop.ActionDisplayName,
                ActionId = prop.ActionId,
                ActionName = prop.ActionName,
                ClientIp = prop.ClientIp,
                EnvironmentUserName = prop.EnvironmentUserName,
                EventType = prop.EventType.GetEnumValue<SystemLogEventType>(),
                MachineName = prop.MachineName,
                Method = prop.Method,
                RenderedMessage = item.RenderedMessage,
                RequestId = prop.RequestId,
                RequestPath = prop.RequestPath,
                UserId = prop.UserId,
                UserFullname = userProfile.Firstname + " " + userProfile.Lastname,
                UtcTimeStamp = item.UtcTimeStamp.ToLocalTime(),
                ClientAgent = prop.ClientAgent[0],
                FormFiles = prop.FormFiles.Any() ? prop.FormFiles : new List<LogDetailFormFile>(),
                CreateFormData = prop.CreateFormData.Any() ? prop.CreateFormData : new List<LogCreateFormData>(),
                DeleteFormData = prop.DeleteFormData.Any() ? prop.DeleteFormData : new List<LogDeleteFormData>(),
                UpdateFormData = prop.UpdateFormData.Any() ? prop.UpdateFormData : new List<LogUpdateFormData>()
            });
        }
    }
}
