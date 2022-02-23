using Helpers;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MES.Domain.Models;
using MES.Domain.Models.Scheduler;
using MES.Infra.Data.Context;
using MES.Mvc.Models;
using MES.Scheduler;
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

namespace MES.Controllers
{

    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class SchedulerController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly ISchedulerFactory _scheduler;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<MessageResource> _localizer;

        public SchedulerController(ApplicationDbContext context, ISchedulerFactory scheduler, GenerateViewNotification notification, UserManager<ApplicationUser> userManager, IStringLocalizer<MessageResource> localizer)
        {
            db = context;
            _scheduler = scheduler;
            _notification = notification;
            _userManager = userManager;
            _localizer = localizer;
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
        public IActionResult SchedulerAction()
        {
            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Scheduler Action Kendo Grid")]
        [ActionFunction("Scheduler Actions")]
        public async Task<IActionResult> SchedulerAction_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(await db.SchedulerAction.AsNoTracking().OrderByDescending(a => a.Id).ToDataSourceResultAsync(request));
        }

        [HttpGet]
        [Display(Name = "Create Scheduler Action")]
        public async Task<IActionResult> CreateScheduler()
        {

            if (!await db.SchedulerPlan.AsNoTracking().AnyAsync())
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
        public async Task<IActionResult> CreateScheduler(CreateSchedulerActionVM s)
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

            var item = new SchedulerAction
            {
                ActionName = s.ActionName,
                ActionType = s.ActionType,
                BaseUrl = string.IsNullOrEmpty(s.BaseUrl) ? null : s.BaseUrl.EndsWith('/') ? s.BaseUrl : s.BaseUrl + "/",
                IsActive = s.IsActive,
                IsSystemic = s.IsSystemic,
                QueryString = s.QueryString,
                UserId = _userManager.GetUserId(User)
            };

            item.SchedulerActionPlans_SchedulerActionId = new List<SchedulerActionPlan>();

            var planIds = s.SelectedPlansId.Split(',');
            var plans = await db.SchedulerPlan.AsNoTracking().Where(a => planIds.Contains(a.RowId)).Select(a => a.Id).ToListAsync();
            foreach (var planId in plans)
            {
                item.SchedulerActionPlans_SchedulerActionId.Add(new SchedulerActionPlan
                {
                    SchedulerActionId = item.Id,
                    SchedulerPlanId = planId,
                });
            }

            db.Add(item);

            try
            {
                await db.SaveChangesAsync();

                TempData.Put("Notification", _notification.GlobalSuccess());
                return RedirectToAction(nameof(SchedulerAction));
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Scheduler")]
        [ActionFunction("Scheduler Actions")]
        public async Task<IActionResult> EditScheduler(string id)
        {
            var item = await db.SchedulerAction.AsNoTracking().FirstOrDefaultAsync(a => a.RowId.Equals(id));

            if (item == null)
                return NotFound();

            var vm = new EditSchedulerActionVM
            {
                ActionName = item.ActionName,
                RowId = item.RowId,
                ActionType = item.ActionType,
                BaseUrl = item.BaseUrl,
                IsActive = item.IsActive,
                IsSystemic = item.IsSystemic,
                QueryString = item.QueryString,
                SchedulerPlans = await db.SchedulerPlan.AsNoTracking()
                .Where(a => db.SchedulerActionPlan.Where(a => a.SchedulerActionId.Equals(item.Id)).Select(a => a.SchedulerPlanId).ToList().Contains(a.Id))
                .ToListAsync()
            };

            foreach (var plan in vm.SchedulerPlans)
            {
                if (plan.Equals(vm.SchedulerPlans.Last()))
                    vm.SelectedPlansId += plan.RowId;
                else
                    vm.SelectedPlansId += $"{plan.RowId},";
            }

            return View("~/Views/Scheduler/Edit/SchedulerAction.cshtml", vm);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Scheduler")]
        [ActionFunction("Scheduler Actions")]
        public async Task<IActionResult> EditScheduler(EditSchedulerActionVM s)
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

            var item = await db.SchedulerAction.Include(a => a.SchedulerActionPlans_SchedulerActionId).ThenInclude(a => a.SchedulerPlan).FirstOrDefaultAsync(a => a.RowId.Equals(s.RowId));
            if (item == null)
                return NotFound();

            s.BaseUrl = string.IsNullOrEmpty(s.BaseUrl) ? null : s.BaseUrl.EndsWith('/') ? s.BaseUrl : s.BaseUrl + "/";

            item.ActionName = s.ActionName;
            item.ActionType = s.ActionType;
            item.BaseUrl = s.BaseUrl;
            item.IsActive = s.IsActive;
            item.IsSystemic = s.IsSystemic;
            item.QueryString = s.QueryString;

            var currentPlanIds = item.SchedulerActionPlans_SchedulerActionId.Select(a => a.SchedulerPlan.RowId).ToList();
            var planIds = s.SelectedPlansId.Split(',');

            var addedPlans = planIds.Where(a => !currentPlanIds.Contains(a)).ToList();
            var removedPlans = currentPlanIds.Where(a => !planIds.Contains(a)).ToList();

            if (addedPlans.Any())
            {
                var scheduler = await _scheduler.GetScheduler();

                var addedPlan = await db.SchedulerPlan.Include(a => a.SchedulerActionPlans_SchedulerPlanId).Where(a => addedPlans.Contains(a.RowId)).ToListAsync();
                foreach (var added in addedPlan)
                {
                    db.Add(new SchedulerActionPlan
                    {
                        SchedulerActionId = item.Id,
                        SchedulerPlanId = added.Id
                    });

                    Execute.AddJob(scheduler, added, item, added.SchedulerActionPlans_SchedulerPlanId.Single(a => a.SchedulerActionId.Equals(item.Id)));
                }
            }

            if (removedPlans.Any())
            {
                var scheduler = await _scheduler.GetScheduler();

                var removedPlanIds = await db.SchedulerPlan.AsNoTracking().Where(a => removedPlans.Contains(a.RowId)).Select(a => a.Id).ToListAsync();
                var actionPlans = await db.SchedulerActionPlan.Where(a => removedPlanIds.Contains(a.SchedulerPlanId) && a.SchedulerActionId.Equals(item.Id)).ToListAsync();
                foreach (var actionPlan in actionPlans)
                {
                    Execute.RemoveJob(scheduler, item.ActionName, actionPlan.Id);
                }

                db.RemoveRange(actionPlans.AsEnumerable());

            }

            db.Update(item);

            try
            {
                await db.SaveChangesAsync();

                TempData.Put("Notification", _notification.GlobalSuccess());
                return RedirectToAction(nameof(SchedulerAction));
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }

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
        public async Task<IActionResult> CreateSchedulerPlan(CreateSchedulerPlanVM s)
        {
            if (string.IsNullOrWhiteSpace(s.Title))
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["Please enter the title"]));
                return Redirect(Request.Headers["Referer"].ToString());
            }

            if (s.Type.Equals((byte)SchedulerPlanTypes.OneTime))
            {
                if (string.IsNullOrEmpty(s.OneTimeOccurrenceTime))
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["Please enter valid date and time"]));
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                var date = s.OneTimeOccurrenceDate.PersianToEnglish().Split('/');
                var time = s.OneTimeOccurrenceTime.PersianToEnglish().Split(':');
                var d = new DateTime(Convert.ToInt32(date[0]), Convert.ToInt32(date[1]), Convert.ToInt32(date[2]), Convert.ToInt32(time[0]), Convert.ToInt32(time[1]), 0, CultureInfo.CurrentCulture.Calendar);

                db.Add(new SchedulerPlan
                {
                    Title = s.Title,
                    Type = s.Type,
                    OneTimeOccurrenceTime = d,
                    StartDate = d,
                    IsActive = s.IsActive
                });
            }
            else
            {
                if (s.RecursEvery < 1)
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["Recurs step must be a positive number and greater than zero"]));
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                var plan = new SchedulerPlan
                {
                    IsActive = s.IsActive,
                    Title = s.Title,
                    Type = s.Type,
                    Frequency = s.Frequency,
                    RecursEvery = s.RecursEvery,
                    DailyFrequenceType = s.DailyFrequenceType,
                    Weekdays = s.Frequency.Equals((byte)SchedulerPlanFrequency.Weekly) ? s.Weekdays : null
                };

                if (s.DailyFrequenceType.Equals((byte)SchedulerPlanDailyFrequence.OccursEvery))
                {
                    if (s.DailyEveryTime < 1)
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["The daily occurs time must be a positive number and greater than zero"]));
                        return Redirect(Request.Headers["Referer"].ToString());
                    }

                    if (s.Frequency.Equals((byte)SchedulerPlanFrequency.Monthly))
                    {
                        if (s.DayOfMonth < 1 && s.DayOfMonth > 12)
                        {
                            TempData.Put("Notification", _notification.CustomError(_localizer["The day of the month must be between 1 and 12"]));
                            return Redirect(Request.Headers["Referer"].ToString());
                        }
                        else
                            plan.DayOfMonth = s.DayOfMonth;
                    }

                    var startAt = s.DailyEveryStartingAtTime.Split(':');
                    var endAt = s.DailyEveryEndingAtTime.Split(':');

                    var startAtDateTime = new DateTime(1, 1, 1, Convert.ToInt32(startAt[0]), Convert.ToInt32(startAt[1]), 0);
                    var endAtDateTime = new DateTime(1, 1, 1, Convert.ToInt32(endAt[0]), Convert.ToInt32(endAt[1]), 0);
                    if (endAtDateTime <= startAtDateTime)
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["The Daily start time must be smaller than daily end time"]));
                        return Redirect(Request.Headers["Referer"].ToString());
                    }

                    plan.DailyEveryType = s.DailyEveryType;
                    plan.DailyEveryTime = s.DailyEveryTime;
                    plan.Frequency = s.Frequency;
                    plan.DailyEveryStartingAtTime = (startAtDateTime.Hour * 60) + startAtDateTime.Minute;
                    plan.DailyEveryEndingAtTime = (endAtDateTime.Hour * 60) + endAtDateTime.Minute;
                }
                else
                {
                    var dailyOnce = s.DailyOnceTime.Split(':');

                    plan.DailyOnceTime = (Convert.ToInt32(dailyOnce[0]) * 60) + Convert.ToInt32(dailyOnce[1]);
                }

                var startDate = s.StartDate.Split('/');
                plan.StartDate = new DateTime(Convert.ToInt32(startDate[0]), Convert.ToInt32(startDate[1]), Convert.ToInt32(startDate[2]), CultureInfo.CurrentCulture.Calendar);

                if (!string.IsNullOrEmpty(s.EndDate))
                {
                    var endDate = s.EndDate.Split('/');
                    plan.EndDate = new DateTime(Convert.ToInt32(endDate[0]), Convert.ToInt32(endDate[1]), Convert.ToInt32(endDate[2]), CultureInfo.CurrentCulture.Calendar);
                    if (plan.EndDate.Value < plan.StartDate)
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["The start date must be smaller than end date"]));
                        return Redirect(Request.Headers["Referer"].ToString());
                    }
                }

                db.Add(plan);
            }

            try
            {
                await db.SaveChangesAsync();

                TempData.Put("Notification", _notification.GlobalSuccess());
                return RedirectToAction(nameof(SchedulerPlan));
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Scheduler Plan")]
        [ActionFunction("Scheduler Plans")]
        public async Task<IActionResult> EditSchedulerPlan(string id)
        {
            var item = await db.SchedulerPlan.FirstOrDefaultAsync(a => a.RowId.Equals(id));
            if (item == null)
                return NotFound();

            var model = new EditSchedulerPlanVM
            {
                IsActive = item.IsActive,
                DailyEveryTime = item.DailyEveryTime,
                DailyEveryType = item.DailyEveryType,
                DailyFrequenceType = item.DailyFrequenceType,
                DayOfMonth = item.DayOfMonth,
                Frequency = item.Frequency,
                Weekdays = item.Weekdays,
                RecursEvery = item.RecursEvery,
                RowId = item.RowId,
                Title = item.Title,
                Type = item.Type,
                StartDate = item.StartDate.ToString("yyyy/MM/dd"),
                EndDate = item.EndDate.HasValue ? item.EndDate.Value.ToString("yyyy/MM/dd", CultureInfo.GetCultureInfo("en-US")) : "",
                OneTimeOccurrenceDate = item.OneTimeOccurrenceTime.HasValue ? item.OneTimeOccurrenceTime.Value.ToString("yyyy/MM/dd") : "",
                OneTimeOccurrenceTime = item.OneTimeOccurrenceTime.HasValue ? item.OneTimeOccurrenceTime.Value.ToString("HH:mm:ss") : "",
                SchedulerActions = await db.SchedulerAction.AsNoTracking()
                .Where(a => db.SchedulerActionPlan.Where(a => a.SchedulerPlanId.Equals(item.Id)).Select(a => a.SchedulerActionId).ToList().Contains(a.Id)).ToListAsync()
            };

            foreach (var action in model.SchedulerActions)
            {
                if (action.Equals(model.SchedulerActions.Last()))
                    model.SelectedActionIds += action.RowId;
                else
                    model.SelectedActionIds += $"{action.RowId},";
            }

            if (item.DailyEveryEndingAtTime != 0)
            {
                int hour = item.DailyEveryEndingAtTime / 60;
                int minutes = item.DailyEveryEndingAtTime % 60;

                model.DailyEveryEndingAtTime = hour < 10 ? $"0{hour}" : hour.ToString();
                model.DailyEveryEndingAtTime += ":";
                model.DailyEveryEndingAtTime += minutes < 10 ? $"0{minutes}" : minutes.ToString();
            }

            if (item.DailyEveryStartingAtTime != 0)
            {
                int hour = item.DailyEveryStartingAtTime / 60;
                int minutes = item.DailyEveryStartingAtTime % 60;

                model.DailyEveryStartingAtTime = hour < 10 ? $"0{hour}" : hour.ToString();
                model.DailyEveryStartingAtTime += ":";
                model.DailyEveryStartingAtTime += minutes < 10 ? $"0{minutes}" : minutes.ToString();
            }

            if (item.DailyOnceTime != 0)
            {
                int hour = item.DailyOnceTime / 60;
                int minutes = item.DailyOnceTime % 60;

                model.DailyOnceTime = hour < 10 ? $"0{hour}" : hour.ToString();
                model.DailyOnceTime += ":";
                model.DailyOnceTime += minutes < 10 ? $"0{minutes}" : minutes.ToString();
            }

            return View("/Views/Scheduler/Edit/SchedulerPlan.cshtml", model);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Scheduler Plan")]
        [ActionFunction("Scheduler Plans")]
        public async Task<IActionResult> EditSchedulerPlan(EditSchedulerPlanVM s)
        {
            var item = await db.SchedulerPlan.Include(a => a.SchedulerActionPlans_SchedulerPlanId).ThenInclude(a => a.SchedulerAction).FirstOrDefaultAsync(a => a.RowId.Equals(s.RowId));
            if (item == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(s.Title))
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["Please enter the title"]));
                return Redirect(Request.Headers["Referer"].ToString());
            }

            item.IsActive = s.IsActive;

            if (s.Type.Equals((byte)SchedulerPlanTypes.OneTime))
            {
                if (string.IsNullOrEmpty(s.OneTimeOccurrenceTime))
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["Please enter valid date and time"]));
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                var date = s.OneTimeOccurrenceDate.PersianToEnglish().Split('/');
                var time = s.OneTimeOccurrenceTime.PersianToEnglish().Split(':');
                var d = new DateTime(Convert.ToInt32(date[0]), Convert.ToInt32(date[1]), Convert.ToInt32(date[2]), Convert.ToInt32(time[0]), Convert.ToInt32(time[1]), 0, CultureInfo.CurrentCulture.Calendar);


                item.Title = s.Title;
                item.Type = s.Type;
                item.OneTimeOccurrenceTime = d;
                item.StartDate = d;

                item.DailyEveryEndingAtTime = 0;
                item.DailyEveryStartingAtTime = 0;
                item.DailyEveryTime = 0;
                item.DailyEveryType = 0;
                item.DailyFrequenceType = 0;
                item.DailyOnceTime = 0;
                item.DayOfMonth = 0;
                item.EndDate = null;
                item.Frequency = 0;
                item.RecursEvery = 1;
                item.Weekdays = "";
            }
            else
            {
                if (s.RecursEvery < 1)
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["Recurs step must be a positive number and greater than zero"]));
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                item.Title = s.Title;
                item.Type = s.Type;
                item.Frequency = s.Frequency;
                item.RecursEvery = s.RecursEvery;
                item.DailyFrequenceType = s.DailyFrequenceType;
                item.Weekdays = s.Frequency.Equals((byte)SchedulerPlanFrequency.Weekly) ? s.Weekdays : null;

                item.DayOfMonth = 0;
                item.DailyEveryType = 0;
                item.DailyEveryTime = 0;
                item.Frequency = 0;
                item.DailyEveryStartingAtTime = 0;
                item.DailyEveryEndingAtTime = 0;
                item.DailyOnceTime = 0;
                item.OneTimeOccurrenceTime = null;
                item.EndDate = null;


                if (s.DailyFrequenceType.Equals((byte)SchedulerPlanDailyFrequence.OccursEvery))
                {
                    if (s.DailyEveryTime < 1)
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["The daily occurs time must be a positive number and greater than zero"]));
                        return Redirect(Request.Headers["Referer"].ToString());
                    }

                    if (s.Frequency.Equals((byte)SchedulerPlanFrequency.Monthly))
                    {
                        if (s.DayOfMonth < 1 && s.DayOfMonth > 12)
                        {
                            TempData.Put("Notification", _notification.CustomError(_localizer["The day of the month must be between 1 and 12"]));
                            return Redirect(Request.Headers["Referer"].ToString());
                        }
                        else
                            item.DayOfMonth = s.DayOfMonth;
                    }

                    var startAt = s.DailyEveryStartingAtTime.PersianToEnglish().Split(':');
                    var endAt = s.DailyEveryEndingAtTime.PersianToEnglish().Split(':');

                    var startAtDateTime = new DateTime(1, 1, 1, Convert.ToInt32(startAt[0]), Convert.ToInt32(startAt[1]), 0);
                    var endAtDateTime = new DateTime(1, 1, 1, Convert.ToInt32(endAt[0]), Convert.ToInt32(endAt[1]), 0);
                    if (endAtDateTime <= startAtDateTime)
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["The Daily start time must be smaller than daily end time"]));
                        return Redirect(Request.Headers["Referer"].ToString());
                    }

                    item.DailyEveryType = s.DailyEveryType;
                    item.DailyEveryTime = s.DailyEveryTime;
                    item.Frequency = s.Frequency;
                    item.DailyEveryStartingAtTime = (startAtDateTime.Hour * 60) + startAtDateTime.Minute;
                    item.DailyEveryEndingAtTime = (endAtDateTime.Hour * 60) + endAtDateTime.Minute;
                }
                else
                {
                    var dailyOnce = s.DailyOnceTime.PersianToEnglish().Split(':');

                    item.DailyOnceTime = (Convert.ToInt32(dailyOnce[0]) * 60) + Convert.ToInt32(dailyOnce[1]);
                }

                var startDate = s.StartDate.PersianToEnglish().Split('/');
                item.StartDate = new DateTime(Convert.ToInt32(startDate[0]), Convert.ToInt32(startDate[1]), Convert.ToInt32(startDate[2]), CultureInfo.CurrentCulture.Calendar);

                if (!string.IsNullOrEmpty(s.EndDate))
                {
                    var endDate = s.EndDate.PersianToEnglish().Split('/');
                    item.EndDate = new DateTime(Convert.ToInt32(endDate[0]), Convert.ToInt32(endDate[1]), Convert.ToInt32(endDate[2]), CultureInfo.CurrentCulture.Calendar);
                    if (item.EndDate.Value < item.StartDate)
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["The start date must be smaller than end date"]));
                        return Redirect(Request.Headers["Referer"].ToString());
                    }
                }
            }

            var currentActionIds = item.SchedulerActionPlans_SchedulerPlanId.Select(a => a.SchedulerAction.RowId).ToList();
            var actionIds = s.SelectedActionIds.Split(',');

            var addedActions = actionIds.Where(a => !currentActionIds.Contains(a)).ToList();
            var removedActions = currentActionIds.Where(a => !actionIds.Contains(a)).ToList();

            if (addedActions.Any())
            {
                var addedAction = await db.SchedulerAction.Where(a => addedActions.Contains(a.RowId)).ToListAsync();
                foreach (var added in addedAction)
                {
                    db.Add(new SchedulerActionPlan
                    {
                        SchedulerActionId = added.Id,
                        SchedulerPlanId = item.Id
                    });
                }
            }

            if (removedActions.Any())
            {
                var scheduler = await _scheduler.GetScheduler();

                var removedActionIds = await db.SchedulerAction.AsNoTracking().Where(a => removedActions.Contains(a.RowId)).Select(a => new { a.Id, a.ActionName }).ToListAsync();
                var actionPlans = await db.SchedulerActionPlan.Where(a => removedActionIds.Select(a => a.Id).Contains(a.SchedulerActionId) && a.SchedulerPlanId.Equals(item.Id)).ToListAsync();
                foreach (var actionPlan in actionPlans)
                {

                    Execute.RemoveJob(scheduler, removedActionIds.Single(a => a.Id.Equals(actionPlan.SchedulerActionId)).ActionName, actionPlan.Id);
                }

                db.RemoveRange(actionPlans.AsEnumerable());

            }


            db.Update(item);

            try
            {

                await db.SaveChangesAsync();

                var actionPlanData = await db.SchedulerActionPlan.Where(ap => ap.SchedulerPlanId == item.Id).Include(o => o.SchedulerAction).Include(o => o.SchedulerPlan).AsNoTracking().ToListAsync();
                var scheduler = await _scheduler.GetScheduler();
                foreach (var ap in actionPlanData.AsParallel())
                {
                    Execute.RemoveJob(scheduler, ap.SchedulerAction.ActionName, ap.Id);
                    Execute.AddJob(scheduler, ap.SchedulerPlan, ap.SchedulerAction, ap);
                }


                TempData.Put("Notification", _notification.GlobalSuccess());
                return RedirectToAction(nameof(SchedulerPlan));
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Get Actions Related To Plan (Ajax)")]
        [ActionFunction("Scheduler Plans")]
        public async Task<IActionResult> GetActionsRelatedToPlan(string rowId)
        {
            var data = await (from a in db.SchedulerActionPlan
                              join b in db.SchedulerAction on a.SchedulerActionId equals b.Id
                              join c in db.SchedulerPlan on a.SchedulerPlanId equals c.Id
                              where c.RowId.Equals(rowId)
                              select new
                              {
                                  name = b.ActionName,
                                  type = b.ActionType.Equals((byte)SchedulerActionTypes.ApiCall) ? _localizer["Api Call"].ToString() : _localizer["Execute Query"].ToString(),
                                  status = b.IsActive ? _localizer["Active"].ToString() : _localizer["Deactive"].ToString()
                              }).AsNoTracking().OrderBy(a => a.name).ToListAsync();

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
            var selectedArray = Array.Empty<string>();

            if (!string.IsNullOrEmpty(selected))
                selectedArray = selected.Split(',');

            return Json(await db.SchedulerPlan.AsNoTracking().Where(a => a.Title.Contains(text) && !selectedArray.Contains(a.RowId)).Select(a => new { a.Title, a.RowId, a.Type, a.Frequency }).ToListAsync());
        }

        public async Task<JsonResult> SchedulerActionFilter(string text, string selected)
        {
            var selectedArray = Array.Empty<string>();

            if (!string.IsNullOrEmpty(selected))
                selectedArray = selected.Split(',');

            return Json(await db.SchedulerAction.AsNoTracking().Where(a => a.ActionName.Contains(text) && !selectedArray.Contains(a.RowId)).Select(a => new { a.ActionName, a.RowId, a.ActionType, a.IsActive }).ToListAsync());
        }
        #endregion
    }
}
