using Helpers;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MES.Data;
using MES.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Controllers
{
    [Authorize]
    public class SupportTicketingController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<MessageResource> _localizer;
        private readonly string culture = CultureInfo.CurrentCulture.Name;

        public SupportTicketingController(ApplicationDbContext context, GenerateViewNotification notification, UserManager<ApplicationUser> userManager, IStringLocalizer<MessageResource> localizer)
        {
            db = context;
            _notification = notification;
            _userManager = userManager;
            _localizer = localizer;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Supporters()
        {
            return View();
        }

        public async Task<IActionResult> Supporters_Read([DataSourceRequest] DataSourceRequest request)
        {
            var data = from a in db.SupportTicketingSupporter
                       join b in db.ApplicationUser on a.UserId equals b.Id
                       where !a.ValidTo.HasValue
                       select new SupporterListVM
                       {
                           FullName = b.Firstname + " " + b.Lastname,
                           Id = a.Id,
                           UserId = b.Id,
                           NickName = a.NickName,
                           RowId = a.RowId,
                           ValidFrom = a.ValidFrom,
                           ValidTo = a.ValidTo
                       };

            return Json(await data.AsNoTracking().OrderBy(a => a.FullName).ToDataSourceResultAsync(request));
        }
    }
}
