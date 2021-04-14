using Helpers;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MES.Data;
using MES.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Controllers
{
    public class NavigationMapController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IWebHostEnvironment _environment;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<MessageResource> _localizer;

        public NavigationMapController(
            ApplicationDbContext context,
            IWebHostEnvironment environment,
            GenerateViewNotification notification,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<MessageResource> localizer)
        {
            db = context;
            _environment = environment;
            _notification = notification;
            _userManager = userManager;
            _localizer = localizer;
        }

        public IActionResult Index()
        {
            return RedirectToActionPermanent(nameof(NavigationMap));
        }

        #region NavigationMap
        public IActionResult NavigationMap()
        {
            return View();
        }

        public async Task<IActionResult> NavigationMap_Read([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                var result = await db.NavigationMap.ToTreeDataSourceResultAsync(request,
                    e => e.Id,
                    e => e.ParentId,
                    e => e
                );

                return Json(result);
            }
            catch (Exception e)
            {

                throw;
            }
        }
        #endregion

        #region NavigationMapType
        public IActionResult NavigationMapType()
        {
            return View();
        }

        public async Task<IActionResult> NavigationMapType_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(await db.NavigationMapType.ToDataSourceResultAsync(request));
        }

        [HttpPost]
        public async Task<IActionResult> CreateNavigationMapType(NavigationMapType n)
        {
            if (ModelState.IsValid)
            {
                db.Add(n);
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

            return RedirectToAction(nameof(NavigationMapType));
        }

        [HttpGet]
        public async Task<IActionResult> EditNavigationMapType(long id)
        {
            return PartialView("_EditNavigationMapType", await db.NavigationMapType.FindAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> EditNavigationMapType(NavigationMapType n)
        {
            if (ModelState.IsValid)
            {
                var item = await db.NavigationMapType.FindAsync(n.Id);
                item.Title = n.Title;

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

            return RedirectToAction(nameof(NavigationMapType));
        }
        #endregion
    }
}
