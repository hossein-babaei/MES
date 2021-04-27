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

            string userId = _userManager.GetUserId(User);

            //var thisUserRooms = await (from a in db.MessageRoomUser
            //                           where a.UserId.Equals(userId)
            //                           join b in db.MessageRoom on a.MessageRoomId equals b.Id
            //                           join c in db.MessageRoomUser on b.Id equals c.MessageRoomId
            //                           where !c.UserId.Equals(userId)
            //                           join d in db.ApplicationUser on c.UserId equals d.Id
            //                           select new
            //                           {
            //                               RoomId = b.Id,
            //                               PartnerName = d.Firstname + " " + d.Lastname,
            //                               UpdatedAt = b.UpdatedAt
            //                           }).OrderByDescending(a => a.UpdatedAt).ToListAsync();

            return View();
        }

        public async Task<JsonResult> FilterUsers(string text)
        {
            var data = await _userManager.Users.Where(a => (a.Firstname + " " + a.Lastname).Contains(text)).Select(a => new
            {
                Id = a.Id,
                Name = a.Firstname + " " + a.Lastname
            }).ToListAsync();
            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> IsUserInHistory(string userId)
        {
            var count = await (from a in db.MessageRoomUser
                               where a.UserId.Equals(_userManager.GetUserId(User))
                               join b in db.MessageRoom on a.MessageRoomId equals b.Id
                               join c in db.MessageRoomUser on b.Id equals c.MessageRoomId
                               where c.UserId.Equals(userId)
                               join d in db.ApplicationUser on c.UserId equals d.Id
                               select d).CountAsync();
            if (count > 0)
                return Json(true);
            else
                return Json(false);
        }

        [HttpPost]
        public async Task<IActionResult> ChatHistory(long messageRoomId, string userId)
        {
            var thisUserId = _userManager.GetUserId(User);
            ViewData["UserId"] = thisUserId;

            ViewData["ChatPartnerInfo"] = await _userManager.FindByIdAsync(userId);

            var data = await db.Message.Include(a => a.ApplicationUser).Where(a => a.MessageRoomId.Equals(messageRoomId) && (a.SenderId.Equals(userId) || a.SenderId.Equals(thisUserId))).OrderBy(a => a.CreatedAt).TakeLast(20).ToListAsync();
            return PartialView("~/Views/Home/_ChatHistory.cshtml", data);
        }

        [HttpPost]
        public async Task<IActionResult> GetUserInfoForNewRoom(string userId)
        {
            return Json(await _userManager.Users.Select(a => new { a.Id, Name = a.Firstname + " " + a.Lastname, a.Avatar }).SingleAsync(a => a.Id.Equals(userId)));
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
