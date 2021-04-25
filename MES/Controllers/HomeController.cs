using MES.Data;
using MES.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger, UserManager<ApplicationUser> userManager)
        {
            db = context;
            _logger = logger;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Chat()
        {
            //ViewData["OnlineUsers"] = await db.MessageUsersStatuses.Include(a => a.ApplicationUser).Where(a => a.IsOnline && !a.UserId.Equals(_userManager.GetUserId(User))).ToListAsync();
            var data = from a in db.ApplicationUser
                       join b in db.MessageUsersStatuses on a.Id equals b.UserId into bb
                       from c in bb.DefaultIfEmpty()
                       where !a.Id.Equals(_userManager.GetUserId(User))
                       select new ChatOnlineUsersVM
                       {
                           ConnectionId = c == null ? "" : c.ConnectionId,
                           Firstname = a.Firstname,
                           Id = a.Id,
                           IsOnline = c == null ? false : c.IsOnline,
                           Lastname = a.Lastname
                       };
            ViewData["OnlineUsers"] = await data.OrderBy(a => a.Firstname).ToListAsync();

            return View();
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
