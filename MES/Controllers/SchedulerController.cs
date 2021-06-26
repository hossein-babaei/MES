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
            return View("/Views/Scheduler/Create/Scheduler.cshtml");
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

                var oneTime = s.OneTimeOccurrenceTime.PersianToEnglish().Split('-');
                var left = oneTime[0].Split('/');
                var right = oneTime[1].Split(':');
                var d = new DateTime(Convert.ToInt32(left[0]), Convert.ToInt32(left[1]), Convert.ToInt32(left[2]), Convert.ToInt32(right[0]), Convert.ToInt32(right[1]), Convert.ToInt32(right[2]), CultureInfo.CurrentCulture.Calendar);
                
                db.Add(new SchedulerPlan
                {
                    Title = s.Title,
                    Type = s.Type,
                    OneTimeOccurrenceTime = d,
                    StartDate = d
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
                    Title = s.Title,
                    Type= s.Type,
                    Frequency = s.Frequency,
                    RecursEvery = s.RecursEvery
                };

                if (s.DailyFrequenceType.Equals((byte)SchedulerPlanDailyFrequence.OccursEvery))
                {
                    if (s.DailyEveryTime < 1)
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["The daily occurs time must be a positive number and greater than zero"]));
                        return Redirect(Request.Headers["Referer"].ToString());
                    }

                    if (s.Frequency.Equals((byte)SchedulerPlanFrequency.Monthly) && (s.DayOfMonth < 1 && s.DayOfMonth > 12))
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["The day of the month must be between 1 and 12"]));
                        return Redirect(Request.Headers["Referer"].ToString());
                    }

                    var startAt = s.DailyEveryStartingAtTime.Split(':');
                    var endAt = s.DailyEveryEndingAtTime.Split(':');

                    var startAtDateTime = new DateTime(1, 1, 1, Convert.ToInt32(startAt[0]), Convert.ToInt32(startAt[1]), Convert.ToInt32(startAt[2]));
                    var endAtDateTime = new DateTime(1, 1, 1, Convert.ToInt32(endAt[0]), Convert.ToInt32(endAt[1]), Convert.ToInt32(endAt[2]));
                    if (endAtDateTime <= startAtDateTime)
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["The Daily start time must be smaller than daily end time"]));
                        return Redirect(Request.Headers["Referer"].ToString());
                    }

                    plan.DailyEveryTime = s.DailyEveryTime;
                    plan.Frequency = s.Frequency;
                    plan.DailyEveryStartingAtTime = startAtDateTime;
                    plan.DailyEveryEndingAtTime
                }

                var startDate = s.StartDate.Split('/');
                var startDateTime = new DateTime(Convert.ToInt32(startDate[0]), Convert.ToInt32(startDate[1]), Convert.ToInt32(startDate[2]));

                if (!string.IsNullOrEmpty(s.EndDate))
                {
                    var endDate = s.EndDate.Split('/');
                    var endDateTime = new DateTime(Convert.ToInt32(endDate[0]), Convert.ToInt32(endDate[1]), Convert.ToInt32(endDate[2]));
                    if (endDateTime < startDateTime)
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["The start date must be smaller than end date"]));
                        return Redirect(Request.Headers["Referer"].ToString());
                    }
                }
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
