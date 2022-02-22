using Helpers;
using MES.Extenstions;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using Microsoft.Extensions.Caching.Memory;
using MES.Application.ViewModels.System;
using MES.Application.Library.Models;
using MES.Application.Web.Interfaces;

namespace MES.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class NavigationMapController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IMemoryCache _memoryCache;
        private readonly IWebHostEnvironment _environment;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<MessageResource> _localizer;
        private readonly IMemoryCacheEntryUpdater _memoryCacheEntryUpdater;
        private readonly string culture = CultureInfo.CurrentCulture.Name;

        public NavigationMapController(
            ApplicationDbContext context,
            IMemoryCache memoryCache,
            IWebHostEnvironment environment,
            GenerateViewNotification notification,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<MessageResource> localizer, 
            IMemoryCacheEntryUpdater memoryCacheEntryUpdater)
        {
            db = context;
            _memoryCache = memoryCache;
            _environment = environment;
            _notification = notification;
            _userManager = userManager;
            _localizer = localizer;
            _memoryCacheEntryUpdater = memoryCacheEntryUpdater;
        }

        [AllowAnonymous]
        public IActionResult Index()
        {
            return RedirectToActionPermanent(nameof(NavigationMapType));
        }

        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Change Navigation Map Sidebar Type")]
        [ActionFunction("System Navigation Type")]
        public async Task<IActionResult> ChangeSidebarType(string rowId)
        {
            var types = _memoryCache.Get<List<SystemNavigationMapTypeViewModel>>(MemoryCacheIds.NavigationMapTypes.ToString());
            if (types.Any(a => a.RowId.Equals(rowId)))
            {
                string userId = _userManager.GetUserId(User);
                var user = await _userManager.FindByIdAsync(userId);
                user.NavigationMapTypeRowId = rowId;
                await _userManager.UpdateAsync(user);

                string profileCacheId = $"{MemoryCacheIds.UserProfile}-{userId}";
                var userProfile = _memoryCache.Get<UserProfileModel>(profileCacheId);
                userProfile.NavigationMapTypeRowId = rowId;
                _memoryCache.Set(profileCacheId, userProfile, new MemoryCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromHours(2),
                    Priority = CacheItemPriority.High
                });
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }

        #region NavigationMap
        [HttpGet("{controller}/{action}/{typeRowId}")]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Navigation Map Tree")]
        [ActionFunction("System Navigation Map")]
        public async Task<IActionResult> NavigationMap(string typeRowId)
        {
            ViewData["NavigaitonMapTypes"] = await db.NavigationMapType.AsNoTracking().OrderBy(a => a.Title).ToListAsync();
            ViewData["TypeRowId"] = typeRowId;
            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Navigation Map Kendo Tree")]
        [ActionFunction("System Navigation Map")]
        public async Task<IActionResult> NavigationMap_Read([DataSourceRequest] DataSourceRequest request, string typeRowId)
        {
            var type = await db.NavigationMapType.AsNoTracking().SingleOrDefaultAsync(a => a.RowId.Equals(typeRowId));
            if (type == null) return BadRequest();

            var languageId = db.SystemLanguage.AsNoTracking().Single(a => a.Name.Equals(culture)).Id;
            var data = from a in db.NavigationMap
                       join b in db.SystemTranslate on a.Title equals b.Key into bb
                       from c in bb.DefaultIfEmpty()
                       where a.TypeId.Equals(type.Id) && (c == null ? true : (c.Type.Equals(SystemTranslateTypes.NavigationMap) && c.LanguageId.Equals(languageId)))
                       select new NavigationMapWithTranslateVM
                       {
                           Id = a.Id,
                           Icon = a.Icon,
                           ParentId = a.ParentId,
                           Sequence = a.Sequence,
                           Title = a.Title,
                           TranslatedTitle = string.IsNullOrEmpty(c.Value) ? "---" : c.Value,
                           Type = a.Type,
                           Url = a.Url
                       };


            var result = await data.OrderBy(a => a.Sequence).ToTreeDataSourceResultAsync(request,
                    e => e.Id,
                    e => e.ParentId,
                    e => e
                );

            return Json(result);
        }

        [HttpGet]
        [Display(Name = "Create Navigation Map")]
        public async Task<IActionResult> CreateNavigationMap(long parentId, string typeRowId)
        {
            ViewData["Parent"] = parentId;
            ViewData["TypeDetail"] = await db.NavigationMapType.AsNoTracking().SingleOrDefaultAsync(a => a.RowId.Equals(typeRowId));

            if (await db.NavigationMap.AsNoTracking().AnyAsync(a => a.ParentId.Equals(parentId)))
                ViewData["Sequence"] = await db.NavigationMap.AsNoTracking().Where(a => a.ParentId.Equals(parentId)).MaxAsync(a => a.Sequence) + 1;
            else
                ViewData["Sequence"] = 1;

            ViewData["Icons"] = await db.NavigationMapIconGallery.AsNoTracking().Select(a => a.IconName).ToListAsync();

            return PartialView("~/Views/NavigationMap/Create/NavigationMap.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Navigation Map")]
        [ActionFunction("System Navigation Map")]
        public async Task<IActionResult> CreateNavigationMap(CreateNavigationMapVM n)
        {
            if (ModelState.IsValid)
            {
                if (n.Type.Equals(NavigationMapTypes.Function))
                {
                    var route = await db.SystemSecurityRoutes.AsNoTracking().Where(a => a.FunctionId.HasValue && a.FunctionId.Value.Equals(n.FunctionId) && a.Type.Equals(n.FunctionRouteType) && a.RowId.Equals(n.FunctionRouteRowId)).OrderBy(a => a.Type).FirstOrDefaultAsync();
                    if (route == null)
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["The selected function has no route."]));
                        return Redirect(Request.Headers["Referer"].ToString());
                    }

                    n.Url = $"{n.Url}{n.FunctionRouteQueryString}";
                }

                var nMap = new SystemNavigationMap
                {
                    FunctionId = n.FunctionId,
                    ParentId = n.ParentId,
                    Sequence = n.Sequence,
                    Title = n.Title,
                    TypeId = n.TypeId,
                    Url = n.Url,
                    IsChild = false,
                    Type = n.Type,
                    RouteId = n.Type.Equals(NavigationMapTypes.Function) ? await db.SystemSecurityRoutes.Where(a => a.RowId.Equals(n.FunctionRouteRowId)).Select(a => a.Id).FirstAsync() : null
                };

                db.Add(nMap);

                //translation section
                var languages = await db.SystemLanguage.AsNoTracking().Where(a => a.IsActive).ToListAsync();
                var currentLanguageId = languages.Single(a => a.Name.Equals(culture)).Id;

                var availableTranslations = await db.SystemTranslate.AsNoTracking().Where(a => a.Key.Equals(n.Title) &&
                a.Type.Equals(SystemTranslateTypes.NavigationMap)).Select(a => a.LanguageId).ToListAsync();
                foreach (var item in languages)
                {
                    if (!availableTranslations.Contains(item.Id))
                    {
                        if (item.Id.Equals(currentLanguageId))
                        {
                            db.Add(new SystemTranslate
                            {
                                Key = n.Title,
                                Value = n.TranslatedTitle,
                                Type = SystemTranslateTypes.NavigationMap,
                                SystemType = SystemTranslateSystemTypes.NavigationMap,
                                LanguageId = currentLanguageId
                            });
                        }
                        else
                        {
                            db.Add(new SystemTranslate
                            {
                                Key = n.Title,
                                Value = n.Title,
                                Type = SystemTranslateTypes.NavigationMap,
                                SystemType = SystemTranslateSystemTypes.NavigationMap,
                                LanguageId = item.Id
                            });
                        }
                    }
                    else
                    {
                        if (item.Id.Equals(currentLanguageId))
                        {
                            var translationRow = db.SystemTranslate.AsNoTracking().Where(a => a.Key.Equals(n.Title) &&
                                    (a.Type.Equals(SystemTranslateTypes.NavigationMap) || a.Type.Equals(SystemTranslateTypes.Function))).FirstOrDefault();

                            translationRow.Value = n.TranslatedTitle;
                            db.SystemTranslate.Update(translationRow);
                        }
                    }
                }
                //end of translation section

                try
                {
                    await db.SaveChangesAsync();

                    await db.Database.ExecuteSqlRawAsync("UPDATE NavigationMap SET IsChild=0");
                    await db.Database.ExecuteSqlRawAsync("UPDATE NavigationMap SET IsChild=1 WHERE Id NOT IN (SELECT ParentId From NavigationMap)");

                    await db.Database.ExecuteSqlRawAsync($"Update NavigationMap Set TreeId = dbo.CreateNavigationMapTreeId(Id) where Id={nMap.Id}");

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
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Navigation Map")]
        [ActionFunction("System Navigation Map")]
        public async Task<IActionResult> EditNavigationMap(long id)
        {
            var item = await db.NavigationMap.FindAsync(id);

            var translateInfo = await db.SystemTranslate.AsNoTracking().SingleOrDefaultAsync(
                a => a.Key.Equals(item.Title) && a.Type.Equals(SystemTranslateTypes.NavigationMap) && a.LanguageId.Equals(db.SystemLanguage.AsNoTracking().Single(a => a.Name.Equals(culture)).Id));

            ViewData["Icons"] = await db.NavigationMapIconGallery.AsNoTracking().Select(a => a.IconName).ToListAsync();

            var model = new EditNavigationMapVM
            {
                FunctionId = item.FunctionId,
                Type = item.Type,
                Title = item.Title,
                Id = item.Id,
                ParentId = item.ParentId,
                Sequence = item.Sequence,
                Url = item.Url,
                Icon = item.Icon,
                TranslatedTitle = translateInfo == null ? "" : translateInfo.Value
            };

            var functionRoute = new SystemRoute();
            if (item.Type.Equals(NavigationMapTypes.Function))
            {
                //ViewData["Functions"] = await db.SystemFunction.AsNoTracking().OrderBy(a => a.Name).ToListAsync();
                if (item.RouteId.HasValue)
                {
                    functionRoute = await db.SystemSecurityRoutes.AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(item.RouteId.Value));
                    model.FunctionRouteQueryString = item.Url.Replace($"/{functionRoute.ControllerName}/{functionRoute.ActionName}", "");
                    model.FunctionRouteRowId = functionRoute.RowId;
                    model.FunctionRouteType = functionRoute.Type;
                }
            }
            return PartialView("~/Views/NavigationMap/Edit/NavigationMap.cshtml", model);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Navigation Map")]
        [ActionFunction("System Navigation Map")]
        public async Task<IActionResult> EditNavigationMap(EditNavigationMapVM n)
        {
            if (ModelState.IsValid)
            {
                if (await db.NavigationMap.AsNoTracking().AnyAsync(a => a.Sequence.Equals(n.Sequence) && a.ParentId.Equals(n.ParentId) && !a.Id.Equals(n.Id)))
                {
                    var maxSeq = await db.NavigationMap.AsNoTracking().Where(a => a.ParentId.Equals(n.ParentId)).MaxAsync(a => a.Sequence);
                    n.Sequence = maxSeq + 1;
                }

                var item = await db.NavigationMap.FindAsync(n.Id);

                //translate section
                var languageId = db.SystemLanguage.AsNoTracking().Single(a => a.Name.Equals(culture)).Id;
                var translateInfo = await db.SystemTranslate
                    .SingleOrDefaultAsync(a => a.Key.Equals(item.Title) && a.Type.Equals(SystemTranslateTypes.NavigationMap) && a.LanguageId.Equals(languageId));
                if (translateInfo == null)
                {
                    db.Add(new SystemTranslate
                    {
                        Key = n.Title,
                        Value = n.TranslatedTitle,
                        Type = SystemTranslateTypes.NavigationMap,
                        SystemType = SystemTranslateSystemTypes.NavigationMap,
                        LanguageId = languageId
                    });
                }
                else if (translateInfo.Value != n.TranslatedTitle || translateInfo.Key != n.Title)
                {
                    if (!await db.SystemTranslate.AsNoTracking().AnyAsync(a => a.Key.Equals(n.Title) && a.Type.Equals(SystemTranslateTypes.NavigationMap) && a.LanguageId.Equals(languageId)))
                    {
                        if (translateInfo.Value != n.TranslatedTitle)
                        {
                            translateInfo.Value = n.TranslatedTitle;
                            translateInfo.LastModifiedDateTime = DateTime.Now;
                        }
                        if (item.Title != n.Title)
                        {
                            translateInfo.Key = n.Title;
                            translateInfo.LastModifiedDateTime = DateTime.Now;
                        }
                        db.Update(translateInfo);
                    }
                }
                //end of translate section

                if (n.Type.Equals(NavigationMapTypes.Function))
                {
                    var route = await db.SystemSecurityRoutes.AsNoTracking().Where(a => a.FunctionId.HasValue && a.FunctionId.Value.Equals(n.FunctionId) && a.Type.Equals(n.FunctionRouteType) && a.RowId.Equals(n.FunctionRouteRowId)).OrderBy(a => a.Type).FirstOrDefaultAsync();
                    if (route == null)
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["The selected function has no route."]));
                        return Redirect(Request.Headers["Referer"].ToString());
                    }

                    n.Url = $"{n.Url}{n.FunctionRouteQueryString}";
                }

                if ((item.Type.Equals(NavigationMapTypes.Url) || item.Type.Equals(NavigationMapTypes.Function)) && (n.Type != NavigationMapTypes.Url && n.Type != NavigationMapTypes.Function))
                    item.Url = null;
                else
                    item.Url = n.Url;

                item.Title = n.Title;
                item.Type = n.Type;
                item.ParentId = n.ParentId;
                item.Sequence = n.Sequence;
                item.Icon = n.Icon;
                item.RouteId = n.Type.Equals(NavigationMapTypes.Function) ? await db.SystemSecurityRoutes.Where(a => a.RowId.Equals(n.FunctionRouteRowId)).Select(a => a.Id).FirstAsync() : null;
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

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Edit Navigation Map Kendo")]
        [ActionFunction("System Navigation Map")]
        public async Task<JsonResult> NavigationMap_Edit([DataSourceRequest] DataSourceRequest request, [Bind(Prefix = "models")] IEnumerable<SystemNavigationMap> navigationMaps)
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

                    if (item.Type.Equals(NavigationMapTypes.Url) && n.Type != NavigationMapTypes.Url)
                        item.Url = null;
                    else
                        item.Url = n.Url;

                    if (item.Title != n.Title)
                    {
                        var languageId = db.SystemLanguage.AsNoTracking().Single(a => a.Name.Equals(culture)).Id;

                        var translateInfo = await db.SystemTranslate.AsNoTracking().FirstOrDefaultAsync(a => a.Key.Equals(item.Title) && a.Type.Equals(SystemTranslateTypes.NavigationMap) && a.LanguageId.Equals(languageId));
                        translateInfo.Key = n.Title;
                        translateInfo.LastModifiedDateTime = DateTime.Now;

                        db.Update(translateInfo);
                    }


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

            return Json(new[] { navigationMaps
    }.ToTreeDataSourceResult(request, ModelState));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Delete Navigation Map")]
        [ActionFunction("System Navigation Map")]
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

        [HttpGet("{controller}/{action}/{rowId}")]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Navigation Map List")]
        [ActionFunction("System Navigation Map")]
        public async Task<IActionResult> List(string rowId)
        {
            var item = await db.NavigationMap.AsNoTracking().Where(a => a.RowId.Equals(rowId)).SingleOrDefaultAsync();
            if (item == null)
                return NotFound();

            ViewData["Parents"] = await db.NavigationMap.AsNoTracking().Where(a => item.TreeId.IsDescendantOf(a.TreeId)).OrderBy(a => a.TreeId).Select(a => new NavigationMapPartialVM
            {
                RowId = a.RowId,
                Title = a.Title,
                Url = a.Url
            }).ToListAsync();

            return View(await db.NavigationMap.Where(a => a.ParentId.Equals(item.Id)).Select(a => new NavigationMapVM
            {
                Id = a.Id,
                RowId = a.RowId,
                Icon = a.Icon,
                IsChild = a.IsChild,
                ParentId = a.ParentId,
                Sequence = a.Sequence,
                Title = a.Title,
                Type = a.Type,
                Url = a.Url
            }).OrderBy(a => a.Sequence).ToListAsync());
        }

        //public async Task<JsonResult> GetNavChildrenJson(long id)
        //{
        //    return Json(await db.NavigationMap.AsNoTracking().Where(a => a.ParentId.Equals(id)).Select(a => new { a.Title, a.RowId, a.Url }).OrderBy(a => a.Title).ToListAsync());
        //}

        [HttpGet]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Navigation Map List Children (Ajax)")]
        [ActionFunction("System Navigation Map")]
        public async Task<IActionResult> GetNavChildrenPartial(long id)
        {
            return PartialView("_NavigationMapChildren", await db.NavigationMap.AsNoTracking().Where(a => a.ParentId.Equals(id)).Select(a => new NavigationMapPartialVM
            {
                RowId = a.RowId,
                Title = a.Title,
                Url = a.Url
            }).OrderBy(a => a.Title).ToListAsync());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Search Navigation Map (Ajax)")]
        [ActionFunction("System Navigation Map")]
        public async Task<IActionResult> SearchNavigationMap(string keyword)
        {
            string navigationMapTypeRowId = "";

            HttpContext.Request.Cookies.TryGetValue("NavigationMapType", out string cookieVal);

            if (string.IsNullOrEmpty(cookieVal))
                navigationMapTypeRowId = await db.NavigationMapType.AsNoTracking().Where(a => a.IsSystemic).Select(a => a.RowId).SingleAsync();
            else
                navigationMapTypeRowId = cookieVal;

            var navigationMapTypeId = await db.NavigationMapType.AsNoTracking().Where(a => a.RowId.Equals(navigationMapTypeRowId)).Select(a => a.Id).SingleAsync();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                return PartialView("~/Views/Shared/Components/NavigationMap/Default.cshtml", await db.NavigationMap.Where(a => a.TypeId.Equals(navigationMapTypeId) && a.TreeId.GetLevel() <= 4).Select(a => new NavigationMapVM
                {
                    Id = a.Id,
                    RowId = a.RowId,
                    Icon = a.Icon,
                    IsChild = a.IsChild,
                    ParentId = a.ParentId,
                    Sequence = a.Sequence,
                    Title = a.Title,
                    Type = a.Type,
                    Url = a.Url
                }).ToListAsync());
            }
            else
            {
                var languageId = db.SystemLanguage.AsNoTracking().Single(a => a.Name.Equals(culture)).Id;

                var data = await (from a in db.NavigationMap
                                  join b in db.SystemTranslate on a.Title equals b.Key into bb
                                  from c in bb.DefaultIfEmpty()
                                  where a.TypeId.Equals(navigationMapTypeId) && a.IsChild && (a.Type.Equals(NavigationMapTypes.Function) || a.Type.Equals(NavigationMapTypes.Url))
                                  && (c == null ? a.Title.Contains(keyword) : c.Type.Equals(SystemTranslateTypes.NavigationMap) && c.Value.Contains(keyword))
                                  join d in db.SystemFunction on a.FunctionId equals d.Id into dd
                                  from e in dd.DefaultIfEmpty()
                                  select new NavigationMapSearchVM
                                  {
                                      Id = a.Id,
                                      RowId = a.RowId,
                                      Icon = a.Icon,
                                      Parent = db.NavigationMap.AsNoTracking().Where(b => b.TreeId.Equals(a.TreeId.GetAncestor(a.TreeId.GetLevel() - 3 <= 0 ? a.TreeId.GetLevel() - 2 <= 0 ? a.TreeId.GetLevel() - 1 <= 0 ? 1 : a.TreeId.GetLevel() - 1 : a.TreeId.GetLevel() - 2 : a.TreeId.GetLevel() - 3))).Select(b => new NavigationMapSearchParentVM { Id = b.Id, Icon = b.Icon, Title = b.Title }).FirstOrDefault(),
                                      Sequence = a.Sequence,
                                      Title = a.Title,
                                      Type = a.Type,
                                      Url = a.Url
                                  }).AsNoTracking().Distinct().ToListAsync();


                //var data = await db.NavigationMap.Include(a => a.SystemFunction)
                //    .Where(a => a.Title.Contains(keyword) && a.TypeId.Equals(navigationMapTypeId) && a.IsChild && (a.Type.Equals((byte)NavigationMapTypes.Function) || a.Type.Equals((byte)NavigationMapTypes.Url))).Select(a => new NavigationMapSearchVM
                //    {
                //        Id = a.Id,
                //        RowId = a.RowId,
                //        Icon = a.Icon,
                //        Parent = db.NavigationMap.AsNoTracking().Where(b => b.TreeId.Equals(a.TreeId.GetAncestor(a.TreeId.GetLevel() - 3 <= 0 ? a.TreeId.GetLevel() - 2 <= 0 ? a.TreeId.GetLevel() - 1 <= 0 ? 1 : a.TreeId.GetLevel() - 1 : a.TreeId.GetLevel() - 2 : a.TreeId.GetLevel() - 3))).Select(b => new NavigationMapSearchParentVM { Id = b.Id, Icon = b.Icon, Title = b.Title }).FirstOrDefault(),
                //        Sequence = a.Sequence,
                //        Title = a.Title,
                //        Type = a.Type,
                //        Url = a.Type.Equals((byte)NavigationMapTypes.Function) ? a.SystemFunction.Url : a.Url
                //    }).ToListAsync();

                return PartialView("_SearchNavigationMap", data);
            }
        }
        #endregion

        #region NavigationMapType
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Navigation Map Type List")]
        [ActionFunction("System Navigation Type")]
        public IActionResult NavigationMapType()
        {
            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Navigation Map Type Kendo Grid")]
        [ActionFunction("System Navigation Type")]
        public async Task<IActionResult> NavigationMapType_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(await db.NavigationMapType.ToDataSourceResultAsync(request));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Navigation Map Type")]
        [ActionFunction("System Navigation Type")]
        public async Task<IActionResult> CreateNavigationMapType(SystemNavigationMapType n)
        {
            if (ModelState.IsValid)
            {
                db.Add(n);
                try
                {
                    await db.SaveChangesAsync();

                    //updating cache
                    await _memoryCacheEntryUpdater.UpdateNavigationMapTypeCache();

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
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Navigation Map Type")]
        [ActionFunction("System Navigation Type")]
        public async Task<IActionResult> EditNavigationMapType(string rowId)
        {
            return PartialView("~/Views/NavigationMap/Edit/NavigationMapType.cshtml", await db.NavigationMapType.FirstOrDefaultAsync(o => o.RowId == rowId));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Navigation Map Type")]
        [ActionFunction("System Navigation Type")]
        public async Task<IActionResult> EditNavigationMapType(SystemNavigationMapType n)
        {
            if (ModelState.IsValid)
            {
                var item = await db.NavigationMapType.FindAsync(n.Id);
                item.Title = n.Title;

                db.Update(item);
                try
                {
                    await db.SaveChangesAsync();

                    //updating cache
                    await _memoryCacheEntryUpdater.UpdateNavigationMapTypeCache();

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

        #region NavigationMapIconGallery
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Navigation Map Icon Gallery")]
        [ActionFunction("System Navigation Map Icon Gallery")]
        public IActionResult NavigationMapIconGallery()
        {
            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Navigation Map Icon Gallery Kendo Grid")]
        [ActionFunction("System Navigation Map Icon Gallery")]
        public async Task<IActionResult> NavigationMapIconGallery_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(await db.NavigationMapIconGallery.ToDataSourceResultAsync(request));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Navigation Map Icon")]
        [ActionFunction("System Navigation Map Icon Gallery")]
        public async Task<IActionResult> CreateNavigationMapIconGallery(IFormFile picture)
        {
            if (picture == null)
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["Please select an image."].ToString()));
                return Redirect(Request.Headers["Referer"].ToString());
            }

            if (picture.Length > 1024000)
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["The maximum size allowed for this image is 1 MB."].ToString()));
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var validTypes = new string[] { "image/svg+xml" };

            if (!validTypes.Contains(picture.ContentType))
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["This image type is not allowed."].ToString()));
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var fileName = Path.GetRandomFileName() + Path.GetExtension(picture.FileName).ToLower();
            var path = Path.Combine(_environment.WebRootPath, "img\\navigation-map", fileName);

            if (!Directory.Exists(Path.Combine(_environment.WebRootPath, "img\\navigation-map")))
            {
                Directory.CreateDirectory(Path.Combine(_environment.WebRootPath, "img\\navigation-map"));
            }

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await picture.CopyToAsync(stream);
            }

            try
            {
                db.Add(new SystemNavigationMapIconGallery { IconName = fileName });
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Edit Navigation Map Icon")]
        [ActionFunction("System Navigation Map Icon Gallery")]
        public async Task<IActionResult> EditNavigationMapIconGallery(string rowId, IFormFile picture)
        {
            var item = await db.NavigationMapIconGallery.FirstOrDefaultAsync(a => a.RowId.Equals(rowId));

            if (item == null)
                return NotFound();

            if (picture == null)
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["Please select an image."].ToString()));
                return Redirect(Request.Headers["Referer"].ToString());
            }

            if (picture.Length > 1024000)
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["The maximum size allowed for this image is 1 MB."].ToString()));
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var validTypes = new string[] { "image/svg+xml" };

            if (!validTypes.Contains(picture.ContentType))
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["This image type is not allowed."].ToString()));
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var path = Path.Combine(_environment.WebRootPath, "img\\navigation-map", item.IconName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await picture.CopyToAsync(stream);
            }

            TempData.Put("Notification", _notification.GlobalSuccess());
            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion
    }
}
