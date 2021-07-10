using Helpers;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MES.Attributes;
using MES.Data;
using MES.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Controllers
{
    public class SecurityController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<MessageResource> _localizer;

        public SecurityController(ApplicationDbContext context, GenerateViewNotification notification, UserManager<ApplicationUser> userManager, IStringLocalizer<MessageResource> localizer)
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

        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Security Route List")]
        public IActionResult SecurityRoute()
        {
            return View();
        }

        public async Task<IActionResult> SecurityRoute_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(await db.SystemSecurityRoutes.Include(a => a.SystemFunction).AsNoTracking().Select(a => new SecurityRouteDataGridVM
            {
                ActionName = a.ActionName,
                ControllerName = a.ControllerName,
                DisplayName = a.DisplayName,
                QueryString = string.IsNullOrWhiteSpace(a.QueryString) ? "---" : a.QueryString,
                RelatedFunctionTitle = a.FunctionId.HasValue ? $"{a.SystemFunction.Name} - {a.SystemFunction.Code}" : "---",
                RowId = a.RowId,
                Type = a.Type
            }).OrderBy(a => a.DisplayName).ToDataSourceResultAsync(request));
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Security Route")]
        public async Task<IActionResult> EditSecurityRoute(string id)
        {
            return PartialView("~/Views/Security/Edit/SecurityRoute.cshtml", await db.SystemSecurityRoutes.AsNoTracking().FirstAsync(a => a.RowId.Equals(id)));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Security Route")]
        public async Task<IActionResult> EditSecurityRoute(SystemSecurityRoute s)
        {
            if (ModelState.IsValid)
            {
                var item = await db.SystemSecurityRoutes.SingleOrDefaultAsync(a => a.RowId.Equals(s.RowId));
                if (item == null)
                    return NotFound();

                item.QueryString = s.QueryString;
                item.Type = s.Type;

                db.Update(item);

                try
                {
                    await db.SaveChangesAsync();
                    TempData.Put("Notification", _notification.GlobalSuccess());
                }
                catch (Exception e)
                {
                    TempData.Put("Notification", _notification.GlobalException(e));
                }
            }
            else
                TempData.Put("Notification", _notification.GlobalFormInvalid());

            return Redirect(Request.Headers["Referer"].ToString());
        }
    }
}
