using Helpers;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MES.Data;
using MES.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
            var result = await db.NavigationMap.OrderBy(a => a.Sequence).ToTreeDataSourceResultAsync(request,
                    e => e.Id,
                    e => e.ParentId,
                    e => e
                );

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> CreateNavigationMap(long parentId)
        {
            ViewData["Parent"] = parentId;
            ViewData["Types"] = await db.NavigationMapType.AsNoTracking().OrderBy(a => a.Id).ToListAsync();
            return PartialView("~/Views/NavigationMap/Create/NavigationMap.cshtml");
        }

        public async Task<JsonResult> NavigationMap_Edit([DataSourceRequest] DataSourceRequest request, NavigationMap n)
        {
            if (ModelState.IsValid)
            {
                var item = await db.NavigationMap.FindAsync(n.Id);
                item.Title = n.Title;
                item.Type = n.Type;
                item.Url = n.Url;
                db.Update(item);

                try
                {
                    await db.SaveChangesAsync();
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("Save error", e.Message);
                }
            }

            return Json(new[] { n }.ToTreeDataSourceResult(request, ModelState));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteNavigationMap(long? id)
        {
            if (!id.HasValue) return BadRequest();

            var item = await db.NavigationMap.AsNoTracking().SingleOrDefaultAsync(a => a.Id.Equals(id.Value));
            if (item == null) return NotFound();

            var thisBranch = await db.NavigationMap.Where(a => a.TreeId.IsDescendantOf(item.TreeId)).ToListAsync();

            db.RemoveRange(thisBranch.AsEnumerable());
            try
            {
                await db.SaveChangesAsync();
                TempData["msg"] = _localizer["Opration was successful. |success"].ToString();

                await db.Database.ExecuteSqlRawAsync("UPDATE NavigationMap SET IsChild=0");
                await db.Database.ExecuteSqlRawAsync("UPDATE NavigationMap SET IsChild=1 WHERE Id NOT IN (SELECT ParentId From NavigationMap)");

                await db.Database.ExecuteSqlRawAsync($"Update NavigationMap Set TreeId = dbo.CreateNavigationMapTreeId(Id) where TreeId.IsDescendantOf('{item.TreeId}') = 1");
            }
            catch (Exception e)
            {
                TempData["msg"] = _localizer["The operation was not successful. Details: {0} |danger", e.Message].ToString();
            }
            return Redirect(Request.Headers["Referer"].ToString());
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
