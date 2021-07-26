using MES.Helpers;
using MES.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net.Http;
using System.Threading.Tasks;

namespace MES.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IHttpClientFactory clientFactory, ILogger<HomeController> logger)
        {
            _clientFactory = clientFactory;
            _logger = logger;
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

            using (var client = _clientFactory.CreateClient())
            {
                var response = await client.GetAsync("https://localhost:44387/api/Authenticate");
            }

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
