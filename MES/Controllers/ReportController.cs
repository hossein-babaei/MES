using Helpers;
using MES.Application.Interfaces.System;
using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Application.Library.StaticContents;
using MES.Application.ViewModels.System;
using MES.Application.Web.Extensions;
using MES.Application.Web.Interfaces;
using MES.Domain.Base.Interfaces;
using MES.Domain.Interfaces.Helpers;
using MES.Hubs;
using MES.Mvc.Helpers;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Localization;
using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Mvc.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class ReportController : BaseController
    {
        private readonly IAdvancedSearch _advancedSearch;
        private readonly ISystemReportConnectionService _reportConnectionService;
        private readonly GenerateViewNotification _notification;
        private readonly IViewEngineService _viewEngineService;
        private readonly ISystemReportQueryDataService _systemReportQueryDataService;

        public ReportController(IStringLocalizer<MessageResource> localizer, IUnitOfWork unitOfWork, IAdvancedSearch advancedSearch, IHubContext<SystemHub> systemHub, ISystemReportConnectionService reportConnectionService, GenerateViewNotification notification, IViewEngineService viewEngineService, ISystemReportQueryDataService systemReportQueryDataService)
            : base(unitOfWork, systemHub, localizer)
        {
            _advancedSearch = advancedSearch;
            _reportConnectionService = reportConnectionService;
            _notification = notification;
            _viewEngineService = viewEngineService;
            _systemReportQueryDataService = systemReportQueryDataService;
        }

        #region SystemReportConnection
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Report Connection")]
        [ActionFunction("System Report Connection", "SystemReportConnectionViewModel")]
        public async Task<IActionResult> SystemReportConnection(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _reportConnectionService.GetAll(pageNum, pageSize);

            ViewData["Html"] = await _viewEngineService.RenderViewToStringAsync(ControllerContext, ViewData, "~/Views/Report/SystemReportConnection.cshtml", new SystemReportConnectionViewModel(), ViewEngineDataCacheLocation.None);
            return View("View");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Report Connection")]
        [ActionFunction("System Report Connection", "PagedListRequestModel")]
        public async Task<IActionResult> SystemReportConnection_Search(PagedListRequestModel request)
        {
            request = _advancedSearch.ProccessRequest(request, "Id", "desc");
            var data = await _reportConnectionService.GetAll(request, _advancedSearch.MakeQuery(request.Input, "SystemReportConnection"));

            ViewData["Data"] = data;
            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Report/SystemReportConnection_Search.cshtml", new SystemReportConnectionViewModel(), ViewEngineDataCacheLocation.None));
        }

        [HttpGet]
        [Display(Name = "Create System Report Connection")]
        public async Task<IActionResult> CreateSystemReportConnection()
        {
            return Ok(await _viewEngineService.RenderPartialToStringAsync(ControllerContext, ViewData, "~/Views/Report/Create/SystemReportConnection.cshtml", new SystemReportConnectionViewModel(), ViewEngineDataCacheLocation.None));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create System Report Connection")]
        [ActionFunction("System Report Connection", "SystemReportConnectionViewModel")]
        public async Task<IActionResult> CreateSystemReportConnection(SystemReportConnectionViewModel s)
        {
            var result = TranslateMessage(await _reportConnectionService.CreateWithConnectionStringValidation(s));
            try
            {
                await SaveChanges();
                result.Add(SuccessMessage());
                TempData.Put("NotificationList", result);
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
                TempData.Put("NotificationList", result);
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit System Report Connection")]
        [ActionFunction("System Report Connection")]
        public async Task<IActionResult> EditSystemReportConnection(string id)
        {
            var item = await _reportConnectionService.Find(id);

            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Report/Edit/SystemReportConnection.cshtml", item, ViewEngineDataCacheLocation.Model));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Report Connection")]
        [ActionFunction("System Report Connection", "SystemReportConnectionViewModel")]
        public async Task<IActionResult> EditSystemReportConnection(SystemReportConnectionViewModel s)
        {
            var result = TranslateMessage(await _reportConnectionService.EditWithConnectionStringValidation(s));

            try
            {
                await SaveChanges();
                result.Add(SuccessMessage());
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }
            TempData.Put("NotificationList", result);

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Delete System Model")]
        [ActionFunction("System Report Connection")]
        public async Task<IActionResult> DeleteSystemReportConnection(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return NotFound();

            var result = TranslateMessage(await _reportConnectionService.Delete(id));
            try
            {
                await SaveChanges();
                result.Add(SuccessMessage());
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }
            TempData.Put("NotificationList", result);

            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        #region SystemReportQueryData
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Report Query Data")]
        [ActionFunction("System Report Query Data", "SystemReportQueryDataViewModel")]
        public async Task<IActionResult> SystemReportQueryData(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _systemReportQueryDataService.GetAll(pageNum, pageSize);

            ViewData["Html"] = await _viewEngineService.RenderViewToStringAsync(ControllerContext, ViewData, "~/Views/Report/SystemReportQueryData.cshtml", new SystemReportQueryDataViewModel(), ViewEngineDataCacheLocation.None);
            return View("View");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Report Query Data")]
        [ActionFunction("System Report Query Data", "PagedListRequestModel")]
        public async Task<IActionResult> SystemReportQueryData_Search(PagedListRequestModel request)
        {
            request = _advancedSearch.ProccessRequest(request, "Id", "desc");
            var data = await _systemReportQueryDataService.GetAll(request, _advancedSearch.MakeQuery(request.Input, "SystemReportQueryData"));

            ViewData["Data"] = data;
            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Report/SystemReportQueryData_Search.cshtml", new SystemReportQueryDataViewModel(), ViewEngineDataCacheLocation.None));
        }

        [HttpGet]
        [Display(Name = "Create System Report Query Data")]
        public async Task<IActionResult> CreateSystemReportQueryData()
        {
            return Ok(await _viewEngineService.RenderPartialToStringAsync(ControllerContext, ViewData, "~/Views/Report/Create/SystemReportQueryData.cshtml", new SystemReportQueryDataViewModel(), ViewEngineDataCacheLocation.None));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create System Report Query Data")]
        [ActionFunction("System Report Query Data", "SystemReportQueryDataViewModel")]
        public async Task<IActionResult> CreateSystemReportQueryData(SystemReportQueryDataViewModel s)
        {
            var result = TranslateMessage(await _systemReportQueryDataService.Create(s));
            try
            {
                await SaveChanges();
                result.Add(SuccessMessage());
                TempData.Put("NotificationList", result);
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
                TempData.Put("NotificationList", result);
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit System Report Query Data")]
        [ActionFunction("System Report Query Data")]
        public async Task<IActionResult> EditSystemReportQueryData(string id)
        {
            var item = await _systemReportQueryDataService.Find(id);

            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Report/Edit/SystemReportQueryData.cshtml", item, ViewEngineDataCacheLocation.Model));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Report Query Data")]
        [ActionFunction("System Report Query Data", "SystemReportQueryDataViewModel")]
        public async Task<IActionResult> EditSystemReportQueryData(SystemReportQueryDataViewModel s)
        {
            var result = TranslateMessage(await _systemReportQueryDataService.Update(s));

            try
            {
                await SaveChanges();
                result.Add(SuccessMessage());
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }
            TempData.Put("NotificationList", result);

            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion
    }
}
