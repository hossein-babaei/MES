using Helpers;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MES.Domain.Models;
using MES.Domain.Models.Scheduler;
using MES.Infra.Data.Context;
using MES.Mvc.Models;
using MES.Application.Scheduler;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Quartz;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using Microsoft.AspNetCore.Authorization;
using MES.Application.Web.Extensions;
using MES.Mvc.Helpers;
using MES.Application.Interfaces.Scheduler;
using MES.Domain.Base.Interfaces;
using MES.Application.ViewModels.Scheduler;
using MES.Application.Library.PresentationNotifier;
using MES.Application.Library.StaticContents;
using X.PagedList;
using MES.Application.Interfaces;

namespace MES.Controllers
{

    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class SchedulerController : BaseController
    {
        private readonly ApplicationDbContext db;
        private readonly ISchedulerFactory _scheduler;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISchedulerActionService _schedulerActionService;
        private readonly ISchedulerPlanService _schedulerPlanService;
        private readonly ISchedulerActionPlanService _schedulerActionPlanService;
        private readonly IAdvancedSearchService _advancedSearch;


        public SchedulerController(ApplicationDbContext context, ISchedulerFactory scheduler, GenerateViewNotification notification, UserManager<ApplicationUser> userManager, IStringLocalizer<MessageResource> localizer, IUnitOfWork unitOfWork, ISchedulerActionService schedulerActionService, ISchedulerPlanService schedulerPlanService, ISchedulerActionPlanService schedulerActionPlanService, IAdvancedSearchService advancedSearch)
        {
            db = context;
            _scheduler = scheduler;
            _notification = notification;
            _userManager = userManager;
            _localizer = localizer;
            _unitOfWork = unitOfWork;
            _schedulerActionService = schedulerActionService;
            _schedulerPlanService = schedulerPlanService;
            _schedulerActionPlanService = schedulerActionPlanService;
            _advancedSearch = advancedSearch;
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Scheduler Report")]
        [ActionFunction("Scheduler Report")]
        public async Task<IActionResult> SchedulerReport(int? p, int? size)
        {
            int pageNumber = p ?? 1;
            int pageSize = size ?? 50;

            return View(await Execute.GetAllJobs(await _scheduler.GetScheduler(), pageNumber, pageSize));
        }

        [AllowAnonymous]
        public IActionResult Index()
        {
            return RedirectToActionPermanent(nameof(SchedulerAction));
        }

        #region SchedulerAction
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Scheduler Action List")]
        [ActionFunction("Scheduler Actions")]
        public async Task<IActionResult> SchedulerAction(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _schedulerActionService.GetAll(pageNum, pageSize);

            return View();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Scheduler Action Search")]
        [ActionFunction("Scheduler Actions")]
        public async Task<IActionResult> SchedulerAction_Search(PagedListRequestModel request)
        {
            request = _advancedSearch.ProccessRequest(request, "Id", "desc");
            var data = await _schedulerActionService.GetAll(request, _advancedSearch.MakeQuery(request.Input, "SchedulerAction"));

            ViewData["Data"] = data;
            return PartialView();
        }

        [HttpGet]
        [Display(Name = "Create Scheduler Action")]
        public async Task<IActionResult> CreateScheduler()
        {

            if (!await _schedulerActionService.Any())
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["Please insert at least one item in the plans before adding a new action."].ToString()));
                return RedirectToAction(nameof(CreateSchedulerPlan));
            }

            return View("/Views/Scheduler/Create/SchedulerAction.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Scheduler Action")]
        [ActionFunction("Scheduler Actions")]
        public async Task<IActionResult> CreateScheduler(CreateSchedulerActionViewModel s)
        {

            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }

            else if (s.ActionType.Equals((byte)SchedulerActionTypes.ApiCall))
            {
                if (string.IsNullOrWhiteSpace(s.BaseUrl))
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["Base url filling is required."].ToString()));
                    return Redirect(Request.Headers["Referer"].ToString());
                }
                else if (!string.IsNullOrWhiteSpace(s.QueryString))
                {
                    var qArray = s.QueryString.Split(',');
                    if (qArray.Length > 1)
                    {
                        s.QueryString = "";
                        foreach (var q in qArray)
                        {
                            if (q.Equals(qArray.Last()))
                                s.QueryString += q;
                            else
                                s.QueryString += $"{q}&";
                        }
                    }
                }
            }

            else if (s.ActionType.Equals((byte)SchedulerActionTypes.ExecuteQuery) && string.IsNullOrWhiteSpace(s.QueryString))
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["Query filling is required."].ToString()));
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var result = new List<PresentationNotifierModel>();
            try
            {
                result = TranslateMessage(await _schedulerActionService.CreateScheduler(s, _userManager.GetUserId(User)));

                if (result.Any(a => a.Type == ViewNotificationTypes.error))
                {
                    TempData.Put("NotificationList", result);
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                result.Add(SuccessMessage());

                TempData.Put("NotificationList", result);

                return RedirectToAction(nameof(SchedulerAction));
            }
            catch (Exception ex)
            {
                result.Add(ExceptionMessage(ex.Message));
            }

            TempData.Put("NotificationList", result);

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Scheduler")]
        [ActionFunction("Scheduler Actions")]
        public async Task<IActionResult> EditScheduler(string id)
        {
            var item = await _schedulerActionService.GetEditSchedulerData(id);

            if (item == null)
                return NotFound();

            return View("~/Views/Scheduler/Edit/SchedulerAction.cshtml", item);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Scheduler")]
        [ActionFunction("Scheduler Actions")]
        public async Task<IActionResult> EditScheduler(EditSchedulerActionViewModel s)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }

            else if (s.ActionType.Equals((byte)SchedulerActionTypes.ApiCall))
            {
                if (string.IsNullOrWhiteSpace(s.BaseUrl))
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["Base url filling is required."].ToString()));
                    return Redirect(Request.Headers["Referer"].ToString());
                }
                else if (!string.IsNullOrWhiteSpace(s.QueryString))
                {
                    var qArray = s.QueryString.Split(',');
                    if (qArray.Length > 1)
                    {
                        s.QueryString = "";
                        foreach (var q in qArray)
                        {
                            if (q.Equals(qArray.Last()))
                                s.QueryString += q;
                            else
                                s.QueryString += $"{q}&";
                        }
                    }
                }
            }

            else if (s.ActionType.Equals((byte)SchedulerActionTypes.ExecuteQuery) && string.IsNullOrWhiteSpace(s.QueryString))
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["Query filling is required."].ToString()));
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var result = new List<PresentationNotifierModel>();
            try
            {
                result = TranslateMessage(await _schedulerActionService.EditScheduler(s));

                if (result.Any(a => a.Type == ViewNotificationTypes.error))
                {
                    TempData.Put("NotificationList", result);
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                result.Add(SuccessMessage());

                TempData.Put("NotificationList", result);

                return RedirectToAction(nameof(SchedulerAction));
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }
            TempData.Put("NotificationList", result);

            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        #region SchedulerPlan
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Scheduler Plan List")]
        [ActionFunction("Scheduler Plans")]
        public IActionResult SchedulerPlan()
        {
            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Scheduler Plan Kendo Grid")]
        [ActionFunction("Scheduler Plans")]
        public async Task<IActionResult> SchedulerPlan_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(await db.SchedulerPlan.AsNoTracking().OrderByDescending(a => a.Id).ToDataSourceResultAsync(request));
        }

        [HttpGet]
        [Display(Name = "Create Scheduler Plan")]
        public IActionResult CreateSchedulerPlan()
        {
            return View("/Views/Scheduler/Create/SchedulerPlan.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Scheduler Plan")]
        [ActionFunction("Scheduler Plans")]
        public async Task<IActionResult> CreateSchedulerPlan(CreateSchedulerPlanViewModel s)
        {
            if (string.IsNullOrWhiteSpace(s.Title))
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["Please enter the title"]));
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var result = new List<PresentationNotifierModel>();
            try
            {
                result = TranslateMessage(await _schedulerPlanService.CreatePlan(s));

                if (result.Any(a => a.Type == ViewNotificationTypes.error))
                {
                    TempData.Put("NotificationList", result);
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                result.Add(SuccessMessage());

                TempData.Put("NotificationList", result);

                return RedirectToAction(nameof(SchedulerPlan));
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }
            TempData.Put("NotificationList", result);

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Scheduler Plan")]
        [ActionFunction("Scheduler Plans")]
        public async Task<IActionResult> EditSchedulerPlan(string id)
        {
            return View("/Views/Scheduler/Edit/SchedulerPlan.cshtml", await _schedulerPlanService.GetEditData(id));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Scheduler Plan")]
        [ActionFunction("Scheduler Plans")]
        public async Task<IActionResult> EditSchedulerPlan(EditSchedulerPlanViewModel s)
        {
            var result = new List<PresentationNotifierModel>();
            try
            {
                result = TranslateMessage(await _schedulerPlanService.EditPlan(s));

                if (result.Any(a => a.Type == ViewNotificationTypes.error))
                {
                    TempData.Put("NotificationList", result);
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                result.Add(SuccessMessage());

                TempData.Put("NotificationList", result);

                return RedirectToAction(nameof(SchedulerPlan));
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }
            TempData.Put("NotificationList", result);

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Get Actions Related To Plan (Ajax)")]
        [ActionFunction("Scheduler Plans")]
        public async Task<IActionResult> GetActionsRelatedToPlan(string rowId)
        {
            var data = await _schedulerActionService.GetRelatedActionByPlanRowId(rowId);

            return Json(data);
        }
        #endregion

        #region ActionPlan
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Scheduler Action Plan List")]
        [ActionFunction("Scheduler Action Plans")]
        public IActionResult SchedulerActionPlan()
        {
            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Scheduler Action Plan Kendo Grid")]
        [ActionFunction("Scheduler Action Plans")]
        public async Task<IActionResult> SchedulerActionPlan_Read([DataSourceRequest] DataSourceRequest request)
        {
            var query = from a in db.SchedulerActionPlan
                        join b in db.SchedulerAction on a.SchedulerActionId equals b.Id
                        join c in db.SchedulerPlan on a.SchedulerPlanId equals c.Id
                        select new SchedulerActionPlanVM
                        {
                            Id = a.Id,
                            ActionRowId = b.RowId,
                            PlanRowId = c.RowId,
                            ActionName = b.ActionName,
                            ActionType = b.ActionType.Equals((byte)SchedulerActionTypes.ApiCall) ? _localizer["Api Call"].ToString() : _localizer["Execute Query"].ToString(),
                            IsActive = b.IsActive || c.IsActive,
                            LastRun = a.LastRun,
                            PlanName = c.Title
                        };

            return Json(await query.AsNoTracking().OrderByDescending(a => a.Id).ToDataSourceResultAsync(request));
        }
        #endregion

        #region AutoCompleteFilter
        public async Task<JsonResult> SchedulerPlanFilter(string text, string selected)
        {
            return Json(await _schedulerPlanService.GetFilterData(text, selected));
        }

        public async Task<JsonResult> SchedulerActionFilter(string text, string selected)
        {
            return Json(await _schedulerActionService.GetFilterData(text, selected));
        }
        #endregion
    }
}
