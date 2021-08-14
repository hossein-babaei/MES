using Helpers;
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
        public async Task<IActionResult> AdvancedSearch(string modelName)
        {
            var data = await db.SystemModel.Include(a => a.Properties).AsNoTracking().FirstOrDefaultAsync(a => a.Name.ToLower().Equals(modelName.ToLower()));

            if (data == null) return NotFound();

            return PartialView("_AdvancedSearch", data);
        }

        [HttpGet]
        [Display(Name = "Home Page")]
        public async Task<IActionResult> Index()
        {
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
