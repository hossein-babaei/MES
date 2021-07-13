using MES.Helpers;
using MES.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace MES.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        [Display(Name = "Home Page")]
        public IActionResult Index()
        {
           // SqlDataAccess sql = new();
           // var result = sql.GetDataReader("Select * From Message", null, System.Data.CommandType.Text);

           //while(result.Read())
           // {
           //     var a = result[0];
           //     var b = result[1];
           // }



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
