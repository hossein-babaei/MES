using Helpers;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MD.PersianDateTime.Standard;
using MES.Data;
using MES.Data.Scheduler;
using MES.Models;
using MES.Scheduler;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Quartz;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Controllers
{
    public class SchedulerController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly ISchedulerFactory _scheduler;
        private readonly GenerateViewNotification _notification;
        private readonly IStringLocalizer<MessageResource> _localizer;

        public SchedulerController(ApplicationDbContext context, ISchedulerFactory scheduler, GenerateViewNotification notification, IStringLocalizer<MessageResource> localizer)
        {
            db = context;
            _scheduler = scheduler;
            _notification = notification;
            _localizer = localizer;
        }

        public async Task<IActionResult> Run()
        {
            await Execute.Run(_scheduler, db);

            return Ok();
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
            return View("/Views/Scheduler/Create/SchedulerAction.cshtml");
        }

        public async Task<JsonResult> SchedulerPlanFilter(string text, List<string> selected)
        {
            return Json(await db.SchedulerPlan.AsNoTracking().Where(a => a.Title.Contains(text) && !selected.Contains(a.RowId)).Select(a => new { a.Title, a.RowId, a.Type, a.Frequency }).ToListAsync());
        }

        public IActionResult SchedulerPlan()
        {
            return View();
        }

        public async Task<IActionResult> SchedulerPlan_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(await db.SchedulerPlan.AsNoTracking().OrderByDescending(a => a.Id).ToDataSourceResultAsync(request));
        }

        [HttpGet]
        public IActionResult CreateSchedulerPlan()
        {
            return View("/Views/Scheduler/Create/SchedulerPlan.cshtml");
        }

        [HttpPost]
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
                OneTimeOccurrenceTime = item.OneTimeOccurrenceTime.HasValue ? item.OneTimeOccurrenceTime.Value.ToString("HH:mm:ss") : ""
            };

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
        public async Task<IActionResult> EditSchedulerPlan(EditSchedulerPlanVM s)
        {
            var item = await db.SchedulerPlan.FirstOrDefaultAsync(a => a.RowId.Equals(s.RowId));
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
                db.Update(item);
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

                db.Update(item);
            }

            try
            {
                await db.SaveChangesAsync();

                TempData.Put("Notification", _notification.GlobalSuccess());
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }
    }
}
