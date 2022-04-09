using Helpers;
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
using MES.Application.Web.Extensions;
using MES.Application.Web.Security.Models;
using MES.Mvc.Helpers;
using MES.Application.Interfaces.System;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Application.Library.StaticContents;
using X.PagedList;
using MES.Application.Interfaces;
using MES.Application.Library.Extensions;
using System.Linq.Expressions;
using System.Linq.Dynamic.Core;

namespace MES.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class NavigationMapController : BaseController
    {
        private readonly ApplicationDbContext db;
        private readonly IMemoryCache _memoryCache;
        private readonly IWebHostEnvironment _environment;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMemoryCacheEntryUpdater _memoryCacheEntryUpdater;
        private readonly ISystemNavigationMapTypeService _systemNavigationMapTypeService;
        private readonly ISystemNavigationMapService _systemNavigationMapService;
        private readonly ISystemNavigationMapIconGalleryService _systemNavigationMapIconGalleryService;
        private readonly ISystemLanguageService _systemLanguageService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAdvancedSearchService _advancedSearch;

        public NavigationMapController(
            ApplicationDbContext context,
            IMemoryCache memoryCache,
            IWebHostEnvironment environment,
            GenerateViewNotification notification,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<MessageResource> localizer,
            IMemoryCacheEntryUpdater memoryCacheEntryUpdater,
            ISystemNavigationMapTypeService systemNavigationMapTypeService,
            ISystemLanguageService systemLanguageService,
            IUnitOfWork unitOfWork,
            ISystemNavigationMapService systemNavigationMapService,
            ISystemNavigationMapIconGalleryService systemNavigationMapIconGalleryService, 
            IAdvancedSearchService advancedSearch)
        {
            db = context;
            _memoryCache = memoryCache;
            _environment = environment;
            _notification = notification;
            _userManager = userManager;
            _localizer = localizer;
            _memoryCacheEntryUpdater = memoryCacheEntryUpdater;
            _systemNavigationMapTypeService = systemNavigationMapTypeService;
            _systemLanguageService = systemLanguageService;
            _unitOfWork = unitOfWork;
            _systemNavigationMapService = systemNavigationMapService;
            _systemNavigationMapIconGalleryService = systemNavigationMapIconGalleryService;
            _advancedSearch = advancedSearch;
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
        public IActionResult NavigationMap(string typeRowId)
        {
            ViewData["TypeRowId"] = typeRowId;
            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Navigation Map Tree")]
        [ActionFunction("System Navigation Map")]
        public async Task<IActionResult> NavigationMap_Tree(string typeRowId, long? itemId, int? level, string cacheId, bool draggable)
        {
            var types = await _systemNavigationMapTypeService.Get();
            ViewData["NavigaitonMapTypes"] = types;
            var type = types.SingleOrDefault(a => a.RowId.Equals(typeRowId));
            if (type == null) return BadRequest();

            if (_memoryCache.TryGetValue($"searchData-{cacheId}", out TreeSearchDataModel searchData))
            {
                return await NavigationMap_Search(searchData, typeRowId);
            }
            else
            {
                ViewData["TypeRowId"] = typeRowId;
                if (!_memoryCache.TryGetValue(cacheId, out List<NavigationMapWithTranslateViewModel> data))
                {
                    var languageId = await _systemLanguageService.GetLanguageIdByCultureName(culture);
                    data = await _systemNavigationMapService.GetTreeData(languageId.Value, type.Id);
                    _memoryCache.Set(cacheId, data, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
                }

                if (level.HasValue)
                {
                    data = data.GetTreeByLevel(level.Value).ToList();
                    _memoryCache.Set(cacheId, data, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
                }
                else if (itemId.HasValue)
                {
                    data = data.GetTreeByParentId(itemId.Value).ToList();
                    _memoryCache.Set(cacheId, data, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
                }


                ViewData["Level"] = level;
                ViewData["Draggable"] = draggable;

                return PartialView("NavigationMap_Tree", data.Where(a => a.IsVisible).OrderBy(a => a.TreeId));
            }
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Search In Navigation Map Tree Cache")]
        [ActionFunction("System Navigation Map")]
        public async Task<IActionResult> NavigationMap_Search(TreeSearchDataModel request, string typeRowId)
        {
            if (string.IsNullOrEmpty(request.CacheId))
                return BadRequest();

            var searchData = (List<NavigationMapWithTranslateViewModel>)_memoryCache.Get(request.CacheId);
            List<NavigationMapWithTranslateViewModel> searchData1 = searchData.Select(o => o.ShallowCopy()).ToList();

            var searchIds = searchData1.AsQueryable().Where(_advancedSearch.MakeWhereCondition(request.Input, "NavigationMapWithTranslateViewModel")).Select(o => o.Id).ToList();
            searchData1 = searchData1.GetSearchTree(searchIds).ToList();

            _memoryCache.Set($"searchData-{request.CacheId}", request, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });

            ViewData["Request"] = request;

            ViewData["Draggable"] = false;
            ViewData["TypeRowId"] = typeRowId;
            ViewData["NavigaitonMapTypes"] = await _systemNavigationMapTypeService.Get();
            return PartialView("NavigationMap_Tree", searchData1.Where(a => a.IsVisible).OrderBy(a => a.TreeId).ToList());
        }

        [HttpDelete]
        public async Task<IActionResult> NavigationMap_Search(string cacheId, string typeRowId)
        {
            _memoryCache.Remove($"searchData-{cacheId}");

            ViewData["Draggable"] = false;
            ViewData["TypeRowId"] = typeRowId;
            ViewData["NavigaitonMapTypes"] = await _systemNavigationMapTypeService.Get();
            return PartialView("NavigationMap_Tree", _memoryCache.Get<List<NavigationMapWithTranslateViewModel>>(cacheId).Where(a => a.IsVisible).OrderBy(a => a.TreeId));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Navigation Map Tree Drag And Drop")]
        [ActionFunction("System Navigation Map")]
        public async Task<IActionResult> NavigationMap_DragDrop(string typeRowId, int? level, string cacheId, long itemToMove, long itemToPaste)
        {
            var types = await _systemNavigationMapTypeService.Get();
            ViewData["NavigaitonMapTypes"] = types;
            var type = types.SingleOrDefault(a => a.RowId.Equals(typeRowId));
            if (type == null) return BadRequest();

            ViewData["TypeRowId"] = typeRowId;

            if (!_memoryCache.TryGetValue(cacheId, out List<NavigationMapWithTranslateViewModel> data))
            {
                var languageId = await _systemLanguageService.GetLanguageIdByCultureName(culture);
                data = await _systemNavigationMapService.GetTreeData(languageId.Value, type.Id);
                _memoryCache.Set(cacheId, data, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
            }


            data.DragDropAction(itemToMove, itemToPaste).ToList();
            _memoryCache.Set(cacheId, data, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });


            ViewData["Level"] = level;
            ViewData["Draggable"] = true;

            return PartialView("NavigationMap_Tree", data.Where(a => a.IsVisible).OrderBy(a => a.TreeId));
        }

        [HttpGet]
        [Display(Name = "Create Navigation Map")]
        public async Task<IActionResult> CreateNavigationMap(long parentId, string typeRowId)
        {
            ViewData["Parent"] = parentId;
            ViewData["TypeDetail"] = await _systemNavigationMapTypeService.Find(typeRowId);

            if (await _systemNavigationMapService.AnyChildren(parentId))
                ViewData["Sequence"] = await _systemNavigationMapService.MaxChildSequence(parentId) + 1;
            else
                ViewData["Sequence"] = 1;

            ViewData["Icons"] = await _systemNavigationMapIconGalleryService.IconNames();

            return PartialView("~/Views/NavigationMap/Create/NavigationMap.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Navigation Map")]
        [ActionFunction("System Navigation Map")]
        public async Task<IActionResult> CreateNavigationMap(CreateNavigationMapViewModel n)
        {
            if (ModelState.IsValid)
            {
                var result = new List<PresentationNotifierModel>();

                try
                {
                    result = TranslateMessage(await _systemNavigationMapService.CreateNavigationMap(n, culture, false));
                    if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                        result.Add(SuccessMessage());
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }

                TempData.Put("NotificationList", result);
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
            ViewData["Icons"] = await _systemNavigationMapIconGalleryService.IconNames();

            return PartialView("~/Views/NavigationMap/Edit/NavigationMap.cshtml", await _systemNavigationMapService.GetEditData(id, culture));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Navigation Map")]
        [ActionFunction("System Navigation Map")]
        public async Task<IActionResult> EditNavigationMap(EditNavigationMapViewModel n)
        {
            if (ModelState.IsValid)
            {
                var result = new List<PresentationNotifierModel>();

                try
                {
                    result = TranslateMessage(await _systemNavigationMapService.EditNavigationMap(n, culture));
                    if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                        result.Add(SuccessMessage());
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }

                TempData.Put("NotificationList", result);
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

            var result = new List<PresentationNotifierModel>();

            try
            {
                result = TranslateMessage(await _systemNavigationMapService.DeleteWithChild(id.Value));
                if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                    result.Add(SuccessMessage());
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }

            TempData.Put("NotificationList", result);

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet("{controller}/{action}/{rowId}")]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Navigation Map List")]
        [ActionFunction("System Navigation Map")]
        public async Task<IActionResult> List(string rowId)
        {
            var item = await _systemNavigationMapService.Find(rowId);
            if (item == null)
                return NotFound();

            ViewData["Parents"] = await _systemNavigationMapService.GetParents(item.TreeId);

            return View(await _systemNavigationMapService.SidebarNavigationMap(item.Id));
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
            return PartialView("_NavigationMapChildren", await _systemNavigationMapService.GetChildren(id));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Search Navigation Map (Ajax)")]
        [ActionFunction("System Navigation Map")]
        public async Task<IActionResult> SearchNavigationMap(string keyword)
        {
            string navigationMapTypeRowId = "";
            var navigationMapTypes = _memoryCache.Get<List<SystemNavigationMapTypeViewModel>>(MemoryCacheIds.NavigationMapTypes.ToString());
            var userProfile = _memoryCache.Get<UserProfileModel>($"{MemoryCacheIds.UserProfile}-{_userManager.GetUserId(User)}");

            if (string.IsNullOrWhiteSpace(userProfile.NavigationMapTypeRowId))
                navigationMapTypeRowId = navigationMapTypes.FirstOrDefault(a => a.IsSystemic).RowId;
            else
                navigationMapTypeRowId = userProfile.NavigationMapTypeRowId;

            var navigationMapTypeId = navigationMapTypes.Single(a => a.RowId.Equals(navigationMapTypeRowId)).Id;

            var userNavigationMap = _memoryCache.Get<List<Application.ViewModels.System.SidebarNavigationMapViewModel>>($"{MemoryCacheIds.NavigationMap}-{User.Identity.Name}-{navigationMapTypeId}");
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return PartialView("~/Views/Shared/Components/NavigationMap/Default.cshtml", userNavigationMap);
            }
            else
            {
                var userNavigationMapIds = userNavigationMap.Select(a => a.Id).ToList();
                var languageId = await _systemLanguageService.GetLanguageIdByCultureName(culture);

                var data = await _systemNavigationMapService.GetSearchData(keyword, languageId.Value, navigationMapTypeId, userNavigationMapIds);

                return PartialView("_SearchNavigationMap", data);
            }
        }
        #endregion

        #region NavigationMapType
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Navigation Map Type List")]
        [ActionFunction("System Navigation Type")]
        public async Task<IActionResult> NavigationMapType(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _systemNavigationMapTypeService.GetAll(pageNum, pageSize);

            return View();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Navigation Map Type Search")]
        [ActionFunction("System Navigation Type")]
        public async Task<IActionResult> NavigationMapType_Search(PagedListRequestModel request)
        {
            request = _advancedSearch.ProccessRequest(request, "Id", "desc");
            var data = await _systemNavigationMapTypeService.GetAll(request, _advancedSearch.MakeQuery(request.Input, "SystemNavigationMapType"));

            ViewData["Data"] = data;
            return PartialView();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Navigation Map Type")]
        [ActionFunction("System Navigation Type")]
        public async Task<IActionResult> CreateNavigationMapType(string title)
        {
            if (!string.IsNullOrWhiteSpace(title))
            {
                var result = TranslateMessage(await _systemNavigationMapTypeService.Create(new SystemNavigationMapTypeViewModel { Title = title, IsSystemic = false }));

                try
                {
                    await _unitOfWork.CommitAsync(); 

                    //updating cache
                    await _memoryCacheEntryUpdater.UpdateNavigationMapTypeCache();

                    result.Add(SuccessMessage());
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }

                TempData.Put("NotificationList", result);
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
            return PartialView("~/Views/NavigationMap/Edit/NavigationMapType.cshtml", await _systemNavigationMapTypeService.Find(rowId));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Navigation Map Type")]
        [ActionFunction("System Navigation Type")]
        public async Task<IActionResult> EditNavigationMapType(SystemNavigationMapTypeViewModel n)
        {
            if (ModelState.IsValid)
            {
                var result = TranslateMessage(await _systemNavigationMapTypeService.Update(n));

                try
                {
                    await _unitOfWork.CommitAsync();

                    //updating cache
                    await _memoryCacheEntryUpdater.UpdateNavigationMapTypeCache();

                    result.Add(SuccessMessage());
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }

                TempData.Put("NotificationList", result);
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
        public async Task<IActionResult> NavigationMapIconGallery(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _systemNavigationMapIconGalleryService.GetAll(pageNum, pageSize);

            return View();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Navigation Map Icon Gallery Serach")]
        [ActionFunction("System Navigation Map Icon Gallery")]
        public async Task<IActionResult> NavigationMapIconGallery_Search(PagedListRequestModel request)
        {
            request = _advancedSearch.ProccessRequest(request, "Id", "desc");
            var data = await _systemNavigationMapTypeService.GetAll(request, _advancedSearch.MakeQuery(request.Input, "SystemNavigationMapIconGallery"));

            ViewData["Data"] = data;
            return PartialView();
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

            var result = TranslateMessage(await _systemNavigationMapIconGalleryService.Create(new SystemNavigationMapIconGalleryViewModel { IconName = fileName }));
            try
            {
                await _unitOfWork.CommitAsync();

                result.Add(SuccessMessage());
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }

            TempData.Put("NotificationList", result);
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Edit Navigation Map Icon")]
        [ActionFunction("System Navigation Map Icon Gallery")]
        public async Task<IActionResult> EditNavigationMapIconGallery(string rowId, IFormFile picture)
        {
            var item = await _systemNavigationMapIconGalleryService.Find(rowId);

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
