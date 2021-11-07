using Helpers;
using MES.Extenstions;
using MD.PersianDateTime.Standard;
using MES.Domain.Models;
using MES.Helpers;
using MES.Infra.Data.Context;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using MES.Mvc.Controllers;
using MES.Application.Library.Enums;
using MES.Application.Library.Localizer;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Base.Interfaces;
using MES.Application.Library.PresentationNotifier;
using System.Collections.Generic;

namespace MES.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext db;
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ISystemTranslateService _systemTranslate;
        private readonly string culture = CultureInfo.CurrentCulture.Name;

        public HomeController(IUnitOfWork unitOfWork, ApplicationDbContext context, ILogger<HomeController> logger, UserManager<ApplicationUser> userManager, ISystemTranslateService systemTranslate)
        {
            _unitOfWork = unitOfWork;
            db = context;
            _logger = logger;
            _userManager = userManager;
            _systemTranslate = systemTranslate;
        }

        [HttpGet]
        [Display(Name = "Home Page")]
        public async Task<IActionResult> Index()
        {
            //var date = UnixTimestamp.ConvertFromUnixTimestamp(1633865704253);

            //var messages = new List<PresentationNotifierModel>();
            //for (int i = 1; i <= 3; i++)
            //{
            //    messages.Add(new PresentationNotifierModel
            //    {
            //        Description = $"Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua {i}",
            //        Title = $"Error {i}",
            //        Type = ViewNotificationTypes.error
            //    });
            //}
            //for (int i = 1; i <= 2; i++)
            //{
            //    messages.Add(new PresentationNotifierModel
            //    {
            //        Description = $"Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua {i}",
            //        Title = $"Success {i}",
            //        Type = ViewNotificationTypes.success
            //    });

            //    messages.Add(new PresentationNotifierModel
            //    {
            //        Description = $"Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua",
            //        Title = $"Success {i}",
            //        Type = ViewNotificationTypes.success
            //    });
            //}

            //TempData.Put("NotificationList", messages);

            //var a = new SystemTranslateViewModel
            //{
            //    Id  = 21808,
            //    Key = "Hossein",
            //    Value = "Hossein111",
            //    LanguageId = 1,
            //    Type = SystemTranslateTypes.PageTitle
            //};
            //await _systemTranslate.Edit(a);

            //await _unitOfWork.CommitAsync();


            //var q = await db.SystemLanguage.Include(a => a.SystemTranslates_LanguageId).ToListAsync();
            //var q2 = await db.SystemLanguage.FromSqlRaw("select         Name AS LanguageName,       DisplayName,       NativeName,       LanguageShortName,       RegionShortName,       IsActive,       IsSystemic, SystemTranslate.Id,       [Key],       Value,       Type,       SystemType,       LanguageId,       SystemTranslate.RowVersion,       SystemTranslate.RowId,       CreateDateTime, LastModifiedDateTime from SystemLanguage join SystemTranslate on SystemLanguage.Id=SystemTranslate.LanguageId ").Join(db.SystemTranslate, a => a.Id, b => b.LanguageId, (a, b) => new { a }).ToListAsync();

            //var x = "ViewsAndContents".GetEnumValue<SystemTranslateTypes>();
            //var data = await db.SystemTranslate.Where("(LanguageId = 1) and Id > 1").ToListAsync();
            //data = data.AsQueryable().Where("Id=2").ToList();
            //var fk = EntityFrameworkExtenstions.GetRelationKey(db, "MES.Domain.Models.SystemLanguage", "MES.Domain.Models.SystemTranslate");

            // var data = await db.SystemTranslate.FromSqlRaw("select * from SystemTranslate").Include(a => a.SystemLanguage).OrderBy("Id", "desc").ToListAsync();

            //db.SystemLanguage.Include(a => a.SystemTranslates_LanguageId).ToList();
            //string year = "1400";
            //string month = "7";
            //string day = "31";

            //if (CultureInfo.CurrentCulture.Name.ToLower().Contains("en"))
            //{
            //    year = "2021";
            //    month = "8";
            //    day = "21";
            //}
            //var date = new DateTime();
            //bool isValid = false;
            //while (isValid == false)
            //    try
            //    {
            //        date = DateTime.Parse($"{year}/{month}/{day}");
            //        isValid = true;
            //    }
            //    catch (FormatException)
            //    {
            //        day = (Convert.ToInt32(day) - 1).ToString();
            //    }

            //var str = date.ToString("yyyy/MM/dd");
            //var finalString = $"{date.Year}/{date.Month}/{date.Day}";

            // SqlDataAccess sql = new();
            // var result = sql.GetDataReader("Select * From Message", null, System.Data.CommandType.Text);

            //while(result.Read())
            // {
            //     var a = result[0];
            //     var b = result[1];
            // }

            string token = await ApiHelper.GetAuthToken(_userManager, User);

            //var navs = await db.NavigationMap.Select(a => a.TreeId).ToListAsync();

            //foreach (var item in navs)
            //{
            //    var str = item.ToString();
            //}


            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetSystemHelpByKey(string key, string type)
        {
            if (string.IsNullOrWhiteSpace(key))
                return BadRequest();

            var enumType = type switch
            {
                "dataAnnotations" => SystemTranslateTypes.DataAnnotations,
                _ => SystemTranslateTypes.ViewsAndContents,
            };

            long currenLanguageId = await db.SystemLanguage.AsNoTracking().Where(a => a.Name.Equals(culture)).Select(a => a.Id).FirstAsync();

            var item = await (from a in db.SystemHelp
                              join b in db.SystemTranslate on a.SystemTranslateId equals b.Id
                              where b.Key.Equals(key) && b.Type.Equals(enumType) && !a.ValidTo.HasValue && b.LanguageId.Equals(currenLanguageId)
                              select a).AsNoTracking().FirstOrDefaultAsync();

            if (item == null)
                return NotFound();

            return PartialView("_SystemHelpModal", item);
        }

        [HttpPost]
        public PartialViewResult ShowNotificationModalByAjax(List<PresentationNotifierModel> messages)
        {
            return PartialView("_NotificationModal", messages);
        }

        public IActionResult AccessDenied()
        {
            return StatusCode(403);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
