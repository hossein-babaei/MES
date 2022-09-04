using Helpers;
using MES.Application.Interfaces.System;
using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Application.Library.Extensions;
using MES.Application.Library.Models;
using MES.Application.Library.PresentationNotifier;
using MES.Application.Library.StaticContents;
using MES.Application.ViewModels.System;
using MES.Application.Web.Extensions;
using MES.Application.Web.Interfaces;
using MES.Domain.Base.Interfaces;
using MES.Domain.Models;
using MES.Hubs;
using MES.Mvc.Helpers;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Mvc.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class ReportController : BaseController
    {
        private readonly ISystemReportConnectionService _reportConnectionService;
        private readonly GenerateViewNotification _notification;
        private readonly IViewEngineService _viewEngineService;
        private readonly ISystemReportQueryDataService _systemReportQueryDataService;
        private readonly ISystemReportListParameterDetailService _systemReportListParameterDetailService;
        private readonly ISystemReportParameterService _systemReportParameterService;
        private readonly ISystemReportService _systemReportService;
        private readonly ISystemReportListParameterService _systemReportListParameterService;
        private readonly ISystemReportDataParameterSystemicValueService _systemReportDataParameterSystemicValueService;
        private readonly ISystemReportDataParameterService _systemReportDataParameterService;
        private readonly IMemoryCacheEntryUpdater _memoryCacheEntryUpdater;
        private readonly IMemoryCache _memoryCache;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReportController(IStringLocalizer<MessageResource> localizer, IUnitOfWork unitOfWork, IHubContext<SystemHub> systemHub, ISystemReportConnectionService reportConnectionService, GenerateViewNotification notification, IViewEngineService viewEngineService, ISystemReportQueryDataService systemReportQueryDataService, ISystemReportListParameterDetailService systemReportListParameterDetailService, ISystemReportParameterService systemReportParameterService, ISystemReportService systemReportService, ISystemReportListParameterService systemReportListParameterService, ISystemReportDataParameterSystemicValueService systemReportDataParameterSystemicValueService, ISystemReportDataParameterService systemReportDataParameterService, IMemoryCacheEntryUpdater memoryCacheEntryUpdater, IMemoryCache memoryCache, UserManager<ApplicationUser> userManager)
            : base(unitOfWork, systemHub, localizer)
        {
            _reportConnectionService = reportConnectionService;
            _notification = notification;
            _viewEngineService = viewEngineService;
            _systemReportQueryDataService = systemReportQueryDataService;
            _systemReportListParameterDetailService = systemReportListParameterDetailService;
            _systemReportParameterService = systemReportParameterService;
            _systemReportService = systemReportService;
            _systemReportListParameterService = systemReportListParameterService;
            _systemReportDataParameterSystemicValueService = systemReportDataParameterSystemicValueService;
            _systemReportDataParameterService = systemReportDataParameterService;
            _memoryCacheEntryUpdater = memoryCacheEntryUpdater;
            _memoryCache = memoryCache;
            _userManager = userManager;
        }

        #region SystemReportViewer
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Report Viewer")]
        [ActionFunction("System Report Viewer")]
        public async Task<IActionResult> Viewer(string id)
        {
            ViewData["Data"] = await _systemReportService.GetViewerItem(id);

            ViewData["Html"] = await _viewEngineService.RenderViewToStringAsync(ControllerContext, ViewData, "~/Views/Report/Viewer.cshtml", new SystemReportItemViewerViewModel(), ViewEngineDataCacheLocation.None);
            return View("View");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Export)]
        [Display(Name = "Show System Report Item For Datasheet Type")]
        [ActionFunction("System Report Viewer")]
        public async Task<IActionResult> ShowReportDataSheet(ShowReportInputViewModel input)
        {
            var data = await _systemReportService.ProcessViewerDatasheetPostRequest(input);

            //string cacheKey = $"Report-{_userManager.GetUserId(User)}-{input.Id}";
            //if (_memoryCache.Get(cacheKey) != null)
            //    _memoryCache.Remove(cacheKey);

            //_memoryCache.Set(cacheKey, data.Data, new MemoryCacheEntryOptions { SlidingExpiration = TimeSpan.FromMinutes(15) });

            return Json(new { SheetData = data.SheetData, SheetBytes = data.SheetBytes });
        }

        //public async Task<IActionResult> SaveReportDataSheet(ShowReportInputViewModel input)
        //{
        //    string cacheKey = $"Report-{_userManager.GetUserId(User)}-{input.Id}";
        //    if (!_memoryCache.TryGetValue(cacheKey, out List<dynamic> data))
        //    {
        //        var freshData = await _systemReportService.ProcessViewerDatasheetPostRequest(input);
        //        data = freshData.Data;

        //        _memoryCache.Set(cacheKey, data, new MemoryCacheEntryOptions { SlidingExpiration = TimeSpan.FromMinutes(15) });
        //    }


        //}
        #endregion

        #region SystemReport
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Report Wizard")]
        [ActionFunction("System Report", "SystemReportManagementViewModel")]
        public async Task<IActionResult> SystemReport(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _systemReportService.GetAll(pageNum, pageSize);

            ViewData["Html"] = await _viewEngineService.RenderViewToStringAsync(ControllerContext, ViewData, "~/Views/Report/SystemReport.cshtml", new SystemReportManagementViewModel(), ViewEngineDataCacheLocation.None);
            return View("View");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Report Wizard Search")]
        [ActionFunction("System Report", "PagedListRequestModel")]
        public async Task<IActionResult> SystemReport_Search(PagedListRequestModel request)
        {
            var data = await _systemReportService.GetAll(request);

            ViewData["Data"] = data;
            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Report/SystemReport_Search.cshtml", new SystemReportManagementViewModel(), ViewEngineDataCacheLocation.None));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create System Report Wizard")]
        [ActionFunction("System Report", "CreateSystemReportViewModel")]
        public async Task<IActionResult> CreateSystemReport(CreateSystemReportViewModel input)
        {
            var result = TranslateMessage(await _systemReportService.CreateSystemReport(input));
            try
            {
                await SaveChangesWhitoutDataChangesAlert();

                result.Add(new PresentationNotifierModel
                {
                    Title = "RowId",
                    Description = await _systemReportService.GetLastReportRowId(),
                    Type = ViewNotificationTypes.notification
                });

                result.Add(SuccessMessage());
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }
            return Json(result);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Create System Report Navigation Map")]
        [ActionFunction("System Report", "SystemReportViewModel")]
        public async Task<IActionResult> CreateSystemReportNavigationMap(string reportRowId, List<CreateSystemReportNavigationMapViewModel> input)
        {
            try
            {
                var result = await _systemReportService.SystemReportNavigationMap(reportRowId, input);

                if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                {
                    result.Add(SuccessMessage());
                    _memoryCacheEntryUpdater.RemoveUserNavigationMapCacheList();
                }

                TempData.Put("NotificationList", result);
            }
            catch (Exception e)
            {
                TempData.Put("NotificationList", new List<PresentationNotifierModel> { new PresentationNotifierModel { Title = "Error", Description = e.Message, Type = ViewNotificationTypes.error } });
                return Json(false);
            }
            return Json(true);
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit System Report Wizard")]
        [ActionFunction("System Report")]
        public async Task<IActionResult> EditSystemReport(string id)
        {
            var item = await _systemReportService.GetEditData(id);

            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Report/Edit/SystemReport.cshtml", item, ViewEngineDataCacheLocation.None));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Report Wizard")]
        [ActionFunction("System Report", "SystemReportParameterViewModel")]
        public async Task<IActionResult> EditSystemReport(EditSystemReportViewModel input)
        {
            var result = TranslateMessage(await _systemReportService.EditSystemReport(input));

            try
            {
                await SaveChangesWhitoutDataChangesAlert();

                result.Add(new PresentationNotifierModel
                {
                    Title = "RowId",
                    Description = input.RowId,
                    Type = ViewNotificationTypes.notification
                });

                result.Add(SuccessMessage());
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }

            return Json(result);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Get Report Data Parameter Systemic Value By ParameterId")]
        [ActionFunction("System Report")]
        public async Task<IActionResult> GetReportDataParameterSystemicValueByParameterId(long reportParameterId)
        {
            var parameterType = await _systemReportParameterService.GetParameterTypeById(reportParameterId);
            return Json(await _systemReportDataParameterSystemicValueService.GetByType(parameterType));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Get Report Data Paramter List By Report Id")]
        [ActionFunction("System Report")]
        public async Task<IActionResult> GetReportDataParamterList(long reportId, long queryDataId)
        {
            return Json(await _systemReportDataParameterService.GetReportDataParamterList(reportId, queryDataId));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Copy Existing Report")]
        [ActionFunction("System Report")]
        public async Task<IActionResult> CopyReport(string id, string title)
        {
            try
            {
                var result = TranslateMessage(await _systemReportService.CopyReport(id, title));
                if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                {
                    result.Add(SuccessMessage());
                    _memoryCacheEntryUpdater.RemoveUserNavigationMapCacheList();
                }
                result.Add(SuccessMessage());
                TempData.Put("NotificationList", result);
                TempData["ShowEditModal"] = await _systemReportService.GetLastReportCopyRowId();
            }
            catch (Exception e)
            {
                TempData.Put("NotificationList", new List<PresentationNotifierModel> { new PresentationNotifierModel { Title = "Error", Description = e.Message, Type = ViewNotificationTypes.error } });
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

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
            var data = await _reportConnectionService.GetAll(request);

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

        [HttpPost]
        public JsonResult TestConnctionString(SystemReportDatabaseType databaseType, string connectionString)
        {
            try
            {
                switch (databaseType)
                {
                    case SystemReportDatabaseType.Sql:
                        var connection = new SqlConnection(connectionString);
                        connection.Open();
                        connection.Close();
                        connection.Dispose();
                        break;
                    case SystemReportDatabaseType.Mongo:
                        var client = new MongoClient(connectionString);
                        _ = client.ListDatabases();
                        break;
                    case SystemReportDatabaseType.Excel:
                        break;
                    default:
                        break;
                }
            }
            catch (Exception)
            {
                return Json(false);
            }
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Get Report Wizard Single Connection")]
        [ActionFunction("System Report Connection")]
        public async Task<IActionResult> GetReportWizardSingleConnection()
        {
            var connection = await _reportConnectionService.GetReportWizardSingleConnection();
            return Json(connection);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Get Properties Related To Query")]
        [ActionFunction("System Report Connection")]
        public async Task<IActionResult> GetQueryProperties(long reportQueryDataId, long reportConnectionId)
        {
            var columns = await _reportConnectionService.GetQueryProperties(reportQueryDataId, reportConnectionId);
            return Json(columns);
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
            var data = await _systemReportQueryDataService.GetAll(request);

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

        #region SystemReportListParameter
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Report List Parameter")]
        [ActionFunction("System Report List Parameter", "SystemReportListParameterViewModel")]
        public async Task<IActionResult> SystemReportListParameter(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _systemReportListParameterService.GetAll(pageNum, pageSize);

            ViewData["Html"] = await _viewEngineService.RenderViewToStringAsync(ControllerContext, ViewData, "~/Views/Report/SystemReportListParameter.cshtml", new SystemReportListParameterViewModel(), ViewEngineDataCacheLocation.None);
            return View("View");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Report List Parameter")]
        [ActionFunction("System Report List Parameter", "PagedListRequestModel")]
        public async Task<IActionResult> SystemReportListParameter_Search(PagedListRequestModel request)
        {
            var data = await _systemReportListParameterService.GetAll(request);

            ViewData["Data"] = data;
            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Report/SystemReportListParameter_Search.cshtml", new SystemReportListParameterViewModel(), ViewEngineDataCacheLocation.None));
        }

        [HttpGet]
        [Display(Name = "Create System Report List Parameter")]
        public async Task<IActionResult> CreateSystemReportListParameter()
        {
            return Ok(await _viewEngineService.RenderPartialToStringAsync(ControllerContext, ViewData, "~/Views/Report/Create/SystemReportListParameter.cshtml", new SystemReportListParameterViewModel(), ViewEngineDataCacheLocation.None));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create System Report List Parameter")]
        [ActionFunction("System Report List Parameter", "SystemReportListParameterViewModel")]
        public async Task<IActionResult> CreateSystemReportListParameter(SystemReportListParameterViewModel s)
        {
            var result = TranslateMessage(await _systemReportListParameterService.Create(s));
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
        [Display(Name = "Edit System Report List Parameter")]
        [ActionFunction("System Report List Parameter")]
        public async Task<IActionResult> EditSystemReportListParameter(string id)
        {
            var item = await _systemReportListParameterService.Find(id);

            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Report/Edit/SystemReportListParameter.cshtml", item, ViewEngineDataCacheLocation.Model));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Report List Parameter")]
        [ActionFunction("System Report List Parameter", "SystemReportListParameterViewModel")]
        public async Task<IActionResult> EditSystemReportListParameter(SystemReportListParameterViewModel s)
        {
            var result = TranslateMessage(await _systemReportListParameterService.Update(s));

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
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Get Report List Parameter Partial")]
        [ActionFunction("System Report List Parameter")]
        public async Task<IActionResult> GetReportListParameterPartial(long? selected)
        {
            ViewData["SelectedId"] = selected;
            return PartialView("_ReportListParametersSelect", await _systemReportListParameterService.Get());
        }
        #endregion

        #region SystemReportListParameterDetail
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Report List Parameter Detail")]
        [ActionFunction("System Report List Parameter Detail", "SystemReportListParameterDetailViewModel")]
        public async Task<IActionResult> SystemReportListParameterDetail(string id, int? p, int? size)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            var listParameterId = await _systemReportListParameterService.GetIdByRowId(id);
            ViewData["ListParameterId"] = listParameterId;
            ViewData["ReadOnlyCondition"] = MakeGlobalSearchReadOnlyCondition(new List<ItemsModel> { new ItemsModel { Column = "ReportListParameterId", ColumnType = "long", ConditionType = "1", Keyword = listParameterId.ToString(), Operator = "eq", Status = true, RelationType = (int)SystemModelPropertyRelationType.None } });

            ViewData["Data"] = await _systemReportListParameterDetailService.GetAll(id, pageNum, pageSize);

            ViewData["Html"] = await _viewEngineService.RenderViewToStringAsync(ControllerContext, ViewData, "~/Views/Report/SystemReportListParameterDetail.cshtml", new SystemReportListParameterDetailViewModel(), ViewEngineDataCacheLocation.None);
            return View("View");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Report List Parameter Detail")]
        [ActionFunction("System Report List Parameter Detail", "PagedListRequestModel")]
        public async Task<IActionResult> SystemReportListParameterDetail_Search(PagedListRequestModel request)
        {
            var data = await _systemReportListParameterDetailService.GetAll(request);

            ViewData["Data"] = data;
            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Report/SystemReportListParameterDetail_Search.cshtml", new SystemReportListParameterDetailViewModel(), ViewEngineDataCacheLocation.None));
        }

        [HttpGet]
        [Display(Name = "Create System Report List Parameter Detail")]
        public async Task<IActionResult> CreateSystemReportListParameterDetail(long reportListParameterId)
        {
            return Ok(await _viewEngineService.RenderPartialToStringAsync(ControllerContext, ViewData, "~/Views/Report/Create/SystemReportListParameterDetail.cshtml", 
                new SystemReportListParameterDetailViewModel { ReportListParameterId = reportListParameterId }, ViewEngineDataCacheLocation.None));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create System Report List Parameter Detail")]
        [ActionFunction("System Report List Parameter Detail", "SystemReportListParameterDetailViewModel")]
        public async Task<IActionResult> CreateSystemReportListParameterDetail(SystemReportListParameterDetailViewModel s)
        {
            var result = TranslateMessage(await _systemReportListParameterDetailService.CreateWithTranslate(s));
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
        [Display(Name = "Edit System Report List Parameter Detail")]
        [ActionFunction("System Report List Parameter Detail")]
        public async Task<IActionResult> EditSystemReportListParameterDetail(string id)
        {
            var item = await _systemReportListParameterDetailService.Find(id);

            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Report/Edit/SystemReportListParameterDetail.cshtml", item, ViewEngineDataCacheLocation.Model));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Report List Parameter Detail")]
        [ActionFunction("System Report List Parameter Detail", "SystemReportListParameterDetailViewModel")]
        public async Task<IActionResult> EditSystemReportListParameterDetail(SystemReportListParameterDetailViewModel s)
        {
            var result = TranslateMessage(await _systemReportListParameterDetailService.EditWithTranslate(s));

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

        //[HttpPost]
        //[ActionType(SystemRouteTypes.Other)]
        //[Display(Name = "Get Report List Parameter Detail Partial")]
        //[ActionFunction("System Report List Parameter Detail")]
        //public async Task<IActionResult> GetReportListParameterDetailPartial(long? selected)
        //{
        //    ViewData["SelectedId"] = selected;
        //    return PartialView("_ReportListParametersSelect", await _systemReportListParameterDetailService.Get());
        //}
        #endregion

        #region SystemReportParameter
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Report Parameter")]
        [ActionFunction("System Report Parameter", "SystemReportParameterViewModel")]
        public async Task<IActionResult> SystemReportParameter(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _systemReportParameterService.GetAll(pageNum, pageSize);

            ViewData["Html"] = await _viewEngineService.RenderViewToStringAsync(ControllerContext, ViewData, "~/Views/Report/SystemReportParameter.cshtml", new SystemReportParameterViewModel(), ViewEngineDataCacheLocation.None);
            return View("View");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Report Query Data")]
        [ActionFunction("System Report Query Data", "PagedListRequestModel")]
        public async Task<IActionResult> SystemReportParameter_Search(PagedListRequestModel request)
        {
            var data = await _systemReportParameterService.GetAll(request);

            ViewData["Data"] = data;
            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Report/SystemReportParameter_Search.cshtml", new SystemReportParameterViewModel(), ViewEngineDataCacheLocation.None));
        }

        [HttpGet]
        [Display(Name = "Create System Report Parameter")]
        public async Task<IActionResult> CreateSystemReportParameter()
        {
            return Ok(await _viewEngineService.RenderPartialToStringAsync(ControllerContext, ViewData, "~/Views/Report/Create/SystemReportParameter.cshtml", new SystemReportParameterViewModel(), ViewEngineDataCacheLocation.None));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create System Report Parameter")]
        [ActionFunction("System Report Parameter", "SystemReportParameterViewModel")]
        public async Task<IActionResult> CreateSystemReportParameter(SystemReportParameterViewModel s)
        {
            var result = TranslateMessage(await _systemReportParameterService.CreateWithTranslate(s));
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
        [Display(Name = "Edit System Report Parameter")]
        [ActionFunction("System Report Parameter")]
        public async Task<IActionResult> EditSystemReportParameter(string id)
        {
            var item = await _systemReportParameterService.Find(id);

            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Report/Edit/SystemReportParameter.cshtml", item, ViewEngineDataCacheLocation.Model));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Report Parameter")]
        [ActionFunction("System Report Parameter", "SystemReportParameterViewModel")]
        public async Task<IActionResult> EditSystemReportParameter(SystemReportParameterViewModel s)
        {
            var result = TranslateMessage(await _systemReportParameterService.EditWithTranslate(s));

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
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Get System Report Parameter Type Partial For Wizard")]
        [ActionFunction("System Report Parameter")]
        public async Task<IActionResult> GetReportWizardParameterType(long reportParameterId)
        {
            ViewData["Type"] = await _systemReportParameterService.GetParameterTypeById(reportParameterId);
            return PartialView("_ReportWizardParameterType");
        }
        #endregion
    }

    
}
