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
using System.Globalization;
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
        private readonly string culture = CultureInfo.CurrentCulture.Name;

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
            //var languageId = db.SystemLanguage.AsNoTracking().Single(a => a.Name.Equals(culture)).Id;
            //var data = from a in db.NavigationMap
            //           join b in db.SystemTranslate on a.Title equals b.Key
            //           where b.Type.Equals((byte)SystemTranslateTypes.NavigationMap) && b.LanguageId.Equals(languageId);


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

            if (await db.NavigationMap.AsNoTracking().AnyAsync(a => a.ParentId.Equals(parentId)))
                ViewData["Sequence"] = await db.NavigationMap.AsNoTracking().Where(a => a.ParentId.Equals(parentId)).MaxAsync(a => a.Sequence) + 1;
            else
                ViewData["Sequence"] = 1;

            return PartialView("~/Views/NavigationMap/Create/NavigationMap.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateNavigationMap(NavigationMap n)
        {
            if (ModelState.IsValid)
            {
                if (n.ParentId != 0)
                    n.TypeId = db.NavigationMap.Single(a => a.Id.Equals(n.ParentId)).TypeId;

                db.Add(n);
                try
                {
                    await db.SaveChangesAsync();

                    await db.Database.ExecuteSqlRawAsync("UPDATE NavigationMap SET IsChild=0");
                    await db.Database.ExecuteSqlRawAsync("UPDATE NavigationMap SET IsChild=1 WHERE Id NOT IN (SELECT ParentId From NavigationMap)");

                    await db.Database.ExecuteSqlRawAsync($"Update NavigationMap Set TreeId = dbo.CreateNavigationMapTreeId(Id) where Id={n.Id}");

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

        [HttpGet]
        public async Task<JsonResult> GetFunctionsJson()
        {
            return Json(await db.SystemFunction.AsNoTracking().Select(a => new 
            {
                a.Name,
                a.Id,
                a.Code
            }).OrderBy(a => a.Name).ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> EditNavigationMap(long id)
        {
            var item = await db.NavigationMap.FindAsync(id);

            ViewData["Types"] = await db.NavigationMapType.AsNoTracking().OrderBy(a => a.Id).ToListAsync();

            if (item.Type.Equals((byte)NavigationMapTypes.Function))
                ViewData["Functions"] = await db.SystemFunction.AsNoTracking().OrderBy(a => a.Name).ToListAsync();

            return PartialView("~/Views/NavigationMap/Edit/NavigationMap.cshtml", item);
        }

        public async Task<IActionResult> EditNavigationMap(NavigationMap n)
        {
            if (ModelState.IsValid)
            {
                if (await db.NavigationMap.AsNoTracking().AnyAsync(a => a.Sequence.Equals(n.Sequence) && a.ParentId.Equals(n.ParentId)))
                {
                    var maxSeq = await db.NavigationMap.AsNoTracking().Where(a => a.ParentId.Equals(n.ParentId)).MaxAsync(a => a.Sequence);
                    n.Sequence = maxSeq + 1;
                }

                var item = await db.NavigationMap.FindAsync(n.Id);

                if (item.Type.Equals((byte)NavigationMapTypes.Url) && n.Type != (byte)NavigationMapTypes.Url)
                    item.Url = null;
                else
                    item.Url = n.Url;

                item.Title = n.Title;
                item.Type = n.Type;
                item.ParentId = n.ParentId;
                item.Sequence = n.Sequence;
                db.Update(item);

                try
                {
                    await db.SaveChangesAsync();

                    await db.Database.ExecuteSqlRawAsync("UPDATE NavigationMap SET IsChild=0");
                    await db.Database.ExecuteSqlRawAsync("UPDATE NavigationMap SET IsChild=1 WHERE Id NOT IN (SELECT ParentId From NavigationMap)");

                    await db.Database.ExecuteSqlRawAsync($"Update NavigationMap Set TreeId = dbo.CreateNavigationMapTreeId(Id) where TreeId.IsDescendantOf('{item.TreeId}') = 1");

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

        public async Task<JsonResult> NavigationMap_Edit([DataSourceRequest] DataSourceRequest request, [Bind(Prefix = "models")] IEnumerable<NavigationMap> navigationMaps)
        {
            if (ModelState.IsValid)
            {
                foreach (var n in navigationMaps)
                {
                    if (await db.NavigationMap.AsNoTracking().AnyAsync(a => a.Sequence.Equals(n.Sequence) && a.ParentId.Equals(n.ParentId)))
                    {
                        var maxSeq = await db.NavigationMap.AsNoTracking().Where(a => a.ParentId.Equals(n.ParentId)).MaxAsync(a => a.Sequence);
                        n.Sequence = maxSeq + 1;
                    }

                    var item = await db.NavigationMap.FindAsync(n.Id);

                    if (item.Type.Equals((byte)NavigationMapTypes.Url) && n.Type != (byte)NavigationMapTypes.Url)
                        item.Url = null;
                    else
                        item.Url = n.Url;

                    item.Title = n.Title;
                    item.ParentId = n.ParentId;
                    item.Sequence = n.Sequence;
                    db.Update(item);

                    try
                    {
                        await db.SaveChangesAsync();

                        await db.Database.ExecuteSqlRawAsync("UPDATE NavigationMap SET IsChild=0");
                        await db.Database.ExecuteSqlRawAsync("UPDATE NavigationMap SET IsChild=1 WHERE Id NOT IN (SELECT ParentId From NavigationMap)");

                        await db.Database.ExecuteSqlRawAsync($"Update NavigationMap Set TreeId = dbo.CreateNavigationMapTreeId(Id) where TreeId.IsDescendantOf('{item.TreeId}') = 1");
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("Save error", e.Message);
                    }
                }
            }

            return Json(new[] { navigationMaps }.ToTreeDataSourceResult(request, ModelState));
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
