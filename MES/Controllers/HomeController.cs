using Helpers;
using MES.Extenstions;
using MD.PersianDateTime.Standard;
using MES.Domain.Models;
using MES.Helpers;
using MES.Infra.Data.Context;
using MES.Models;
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

namespace MES.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext db, ILogger<HomeController> logger, UserManager<ApplicationUser> userManager)
        {
            this.db = db;
            _logger = logger;
            _userManager = userManager;
        }

        [HttpPost("/advanced-search")]
        public async Task<IActionResult> AdvancedSearch(string modelName, string type)
        {
            var data = await db.SystemModel.Include(a => a.Properties_SystemModelId).AsNoTracking().FirstOrDefaultAsync(a => a.Name.ToLower().Equals(modelName.ToLower()));

            if (data == null) return NotFound();

            string partialName = "_AdvancedSearchInRelation";
            if (type == "initial")
                partialName = "_AdvancedSearch";

            return PartialView(partialName, data);
        }

        [HttpGet]
        [Display(Name = "Home Page")]
        public async Task<IActionResult> Index()
        {

            //var data = await db.SystemTranslate.FromSqlRaw("select * from SystemTranslate").Where(o => o.Id == 2).Where(" Id = 1").Include(a => a.SystemLanguage).OrderBy("Id", EntityFrameworkExtenstions.OrderType.Asc).ToListAsync();

            var data = EntityFrameworkExtenstions.GetRelationKey(db, "MES.Domain.Models.SystemLanguage", "MES.Domain.Models.SystemTranslate");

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
