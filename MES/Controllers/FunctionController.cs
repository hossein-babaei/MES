using Helpers;
using MES.Data;
using MES.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Controllers
{
    public class FunctionController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<MessageResource> _localizer;
        private readonly string culture = CultureInfo.CurrentCulture.Name;

        public FunctionController(ApplicationDbContext context, GenerateViewNotification notification, UserManager<ApplicationUser> userManager, IStringLocalizer<MessageResource> localizer)
        {
            db = context;
            _notification = notification;
            _userManager = userManager;
            _localizer = localizer;
        }

        public async Task<IActionResult> Index(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? 15;

            ViewData["Data"] = await db.SystemFunction.AsNoTracking().OrderBy(a => a.Code).ToPagedListAsync(pageNum, pageSize);
            return View();
        }
    }
}
