using Helpers;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;
using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System.Collections.Generic;
using MES.Application.Web.Interfaces;
using MES.Application.Web.Extensions;
using MES.Application.ViewModels.System;
using MES.Application.Library.Extenstions;
using MES.Mvc.Helpers;
using MES.Application.Interfaces.System;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Application.Library.StaticContents;
using MES.Application.Interfaces;
using MES.Application.Library.Models;
using Microsoft.Extensions.Caching.Memory;
using MES.Application.Library.Extensions;

namespace MES.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class FunctionController : BaseController
    {
        private readonly ApplicationDbContext db;
        private readonly IUnitOfWork _unitOfWork;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMemoryCacheEntryUpdater _memoryCacheEntryUpdater;
        private readonly ISystemRouteService _systemRouteService;
        private readonly ISystemSubModuleService _systemSubModuleService;
        private readonly ISystemFunctionService _systemFunctionService;
        private readonly ISystemLanguageService _systemLanguageService;
        private readonly IAdvancedSearchService _advancedSearch;
        private readonly IMemoryCache _memoryCache;

        public FunctionController(ApplicationDbContext context, IUnitOfWork unitOfWork, GenerateViewNotification notification, UserManager<ApplicationUser> userManager, IStringLocalizer<MessageResource> localizer, IMemoryCacheEntryUpdater memoryCacheEntryUpdater, ISystemRouteService systemRouteService, ISystemSubModuleService systemSubModuleService, ISystemFunctionService systemFunctionService, ISystemLanguageService systemLanguageService, IAdvancedSearchService advancedSearch, IMemoryCache memoryCache)
        {
            db = context;
            _unitOfWork = unitOfWork;
            _notification = notification;
            _userManager = userManager;
            _localizer = localizer;
            _memoryCacheEntryUpdater = memoryCacheEntryUpdater;
            _systemRouteService = systemRouteService;
            _systemSubModuleService = systemSubModuleService;
            _systemFunctionService = systemFunctionService;
            _systemLanguageService = systemLanguageService;
            _advancedSearch = advancedSearch;
            _memoryCache = memoryCache;
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Functions")]
        [ActionFunction("System Function")]
        public async Task<IActionResult> Index(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            var languageId = await _systemLanguageService.GetLanguageIdByCultureName(culture);

            ViewData["Data"] = await _systemFunctionService.GetWithTranslate(pageNum, pageSize, languageId.Value);
            return View();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Functions Search")]
        [ActionFunction("System Function")]
        public async Task<IActionResult> Function_Search(PagedListRequestModel request)
        {
            request = _advancedSearch.ProccessRequest(request, "Id", "desc");
            var languageId = await _systemLanguageService.GetLanguageIdByCultureName(culture);
            var data = await _systemFunctionService.GetWithTranslate(request, _advancedSearch.MakeQuery(request.Input, "SystemFunctionWithTranslateView"), languageId.Value);

            ViewData["Data"] = data;
            return PartialView();
        }

        [HttpGet]
        [Display(Name = "Create System Function")]
        public async Task<IActionResult> CreateSystemFunction()
        {
            var subModules = await _systemSubModuleService.Get();
            ViewData["SubModules"] = subModules.OrderBy(a => a.Code).ToList();
            ViewData["Routes"] = await _systemRouteService.GetRoutesWithoutFunction();
            return PartialView("~/Views/Function/Create/SystemFunction.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create System Function")]
        [ActionFunction("System Function")]
        public async Task<IActionResult> CreateSystemFunction(CreateSystemFunctionViewModel f)
        {
            if (ModelState.IsValid)
            {
                //checking route
                if (f.Routes.Length == 0)
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["Please select at least one route."].ToString()));
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                // checking duplicate code
                if (await _systemFunctionService.Any(f.Code))
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["Your entered code is duplicate."].ToString()));
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                var result = new List<PresentationNotifierModel>();
                try
                {
                    result = TranslateMessage(await _systemFunctionService.CreateSystemFunctionWithTranslate(f, _userManager.GetUserId(User), culture));

                    if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                    {
                        //updating cache
                        await _memoryCacheEntryUpdater.UpdateSecurityRouteWithFunctionCache(culture);

                        result.Add(SuccessMessage());
                    }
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
        [Display(Name = "Edit System Function")]
        [ActionFunction("System Function")]
        public async Task<IActionResult> EditSystemFunction(long id)
        {
            var item = await _systemFunctionService.GetEditFunctionData(id, culture);

            var translateInfo = await db.SystemTranslate.AsNoTracking().FirstOrDefaultAsync(
               a => a.Key.Equals(item.Name) && a.Type.Equals(SystemTranslateTypes.NavigationMap) && a.LanguageId.Equals(db.SystemLanguage.AsNoTracking().Single(a => a.Name.Equals(culture)).Id));

            var subModules = await _systemSubModuleService.Get();
            ViewData["SubModules"] = subModules.OrderBy(a => a.Code).ToList();
            ViewData["Routes"] = await _systemRouteService.GetRoutesWithoutFunction(item.Routes);

            return PartialView("~/Views/Function/Edit/SystemFunction.cshtml", item);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Function")]
        [ActionFunction("System Function")]
        public async Task<IActionResult> EditSystemFunction(EditSystemFunctionViewModel f)
        {
            if (ModelState.IsValid)
            {
                var result = _systemFunctionService.EditSystemFunctionWithTranslate(f, culture);
                try
                {
                    await _unitOfWork.CommitAsync();

                    //updating cache
                    await _memoryCacheEntryUpdater.UpdateSecurityRouteWithFunctionCache(culture);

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

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Redirect To Function Route By Code (Ajax)")]
        [ActionFunction("System Function")]
        public async Task<IActionResult> RedirectByCode(string code)
        {
            var data = await _systemFunctionService.RedirectByCodeQuery(code);
            if (data != null)
                if (string.IsNullOrWhiteSpace(data.QueryString))
                    return Redirect($"{data.ControllerName}/{data.ActionName}");
                else
                    return Redirect($"{data.ControllerName}/{data.ActionName}{(data.QueryString.Contains('=') ? "?" : "/")}{data.QueryString}");

            TempData.Put("Notification", _notification.CustomError(_localizer["The code entered did not contain any results."].ToString()));
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Get System Functions As Json For Navigation Map (Ajax)")]
        [ActionFunction("System Function")]
        public async Task<JsonResult> GetFunctionsJsonForNavigationMap()
        {
            return Json(await _systemFunctionService.NavigationMapFunctions());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Get System Function Route By Type For Navigation Map (Ajax)")]
        [ActionFunction("System Function")]
        public async Task<JsonResult> GetFunctionRouteByType(int type, long id)
        {
            var item = await _systemRouteService.FunctionRouteByType(id, type.GetEnumValue<SystemRouteTypes>());

            if (item == null)
                return Json(new { msg = _localizer["Your selected system function has no url with this type."].ToString(), status = "error" });
            else
                return Json(new { url = item.Url, rowId = item.RowId, status = "success" });
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Get System Functions As Json For New Ticket (Ajax)")]
        [ActionFunction("System Function")]
        public async Task<JsonResult> GetFunctionBySubModuleIdJson(long subModuleId)
        {
            var functions = await _systemFunctionService.IdTitlePair(subModuleId);

            return Json(functions);
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Function Tree For Create Supporter")]
        [ActionFunction("System Function")]
        public async Task<IActionResult> FunctionTree_Read(long? itemId, string cacheId, bool? isChecked)
        {
            //if (_memoryCache.TryGetValue($"searchData-{cacheId}", out TreeSearchDataModel searchData))
            //{
            //    return FunctionTree_Search(searchData, itemId, isChecked);
            //}
            //else
            //{
            if (!_memoryCache.TryGetValue(cacheId, out List<SupporterFunctionTreeViewModel> data))
            {
                var languageId = await _systemLanguageService.GetLanguageIdByCultureName(culture);
                data = await _systemFunctionService.GetTreeData(languageId.Value);
                _memoryCache.Set(cacheId, data, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
            }

            if (itemId.HasValue && !isChecked.HasValue)
            {
                data = data.GetTreeByParentId(itemId.Value).ToList();
                _memoryCache.Set(cacheId, data, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
            }

            if (isChecked.HasValue)
            {
                data = data.CheckBoxAction(itemId.Value, isChecked.Value).ToList();
                _memoryCache.Set(cacheId, data, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
            }

            return PartialView("FunctionTree_Read", data.Where(a => a.IsVisible).OrderBy(a => a.TreeId).ToList());
            //}
        }

        //[HttpPost]
        //[ActionType(SystemRouteTypes.Execute)]
        //[Display(Name = "Search In System Function Tree Cache For Create Supporter")]
        //[ActionFunction("System Function")]
        //public IActionResult FunctionTree_Search(TreeSearchDataModel request, long? itemId, bool? isChecked)
        //{
        //    if (string.IsNullOrEmpty(request.CacheId))
        //        return BadRequest();

        //    var searchData = (List<CreateSupporterFunctionTreeViewModel>)_memoryCache.Get(request.CacheId);
        //    List<CreateSupporterFunctionTreeViewModel> searchData1 = searchData.Select(o => o.ShallowCopy()).ToList();

        //    var searchIds = searchData1.AsQueryable().Where(_advancedSearch.MakeWhereCondition(request.Input, "CreateSupporterFunctionTreeViewModel")).Select(o => o.Id).ToList();
        //    searchData1 = searchData1.GetSearchTree(searchIds).ToList();

        //    if (itemId.HasValue && !isChecked.HasValue)
        //    {
        //        searchData1 = searchData1.GetTreeByParentId(itemId.Value).ToList();
        //        _memoryCache.Set($"searchData-{request.CacheId}", searchData1, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
        //    }

        //    if (isChecked.HasValue)
        //    {
        //        searchData1 = searchData1.CheckBoxAction(itemId.Value, isChecked.Value).ToList();
        //        var originData = _memoryCache.Get<List<CreateSupporterFunctionTreeViewModel>>(request.CacheId);
        //        originData = searchData1.SyncOriginDataIsChecked(originData).ToList();

        //        _memoryCache.Set(request.CacheId, originData, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
        //        _memoryCache.Set($"searchData-{request.CacheId}", searchData1, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
        //    }

        //    if (!itemId.HasValue && !isChecked.HasValue)
        //        _memoryCache.Set($"searchData-{request.CacheId}", request, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });

        //    ViewData["Request"] = request;
        //    return PartialView("FunctionTree_Read", searchData1.Where(a => a.IsVisible).OrderBy(a => a.TreeId).ToList());
        //}

        //[HttpDelete]
        //public IActionResult FunctionTree_Search(string cacheId)
        //{
        //    _memoryCache.Remove($"searchData-{cacheId}");

        //    return PartialView("FunctionTree_Read", _memoryCache.Get<List<CreateSupporterFunctionTreeViewModel>>(cacheId).Where(a => a.IsVisible).OrderBy(a => a.TreeId).ToList());
        //}

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Function Tree For Edit Supporter")]
        [ActionFunction("System Function")]
        public async Task<IActionResult> FunctionTreeEdit_Read(string rowId, long? itemId, string cacheId, bool? isChecked)
        {
            if (!_memoryCache.TryGetValue(cacheId, out List<SupporterFunctionTreeViewModel> data))
            {
                var languageId = await _systemLanguageService.GetLanguageIdByCultureName(culture);
                data = await _systemFunctionService.GetTreeData(languageId.Value, rowId);
                _memoryCache.Set(cacheId, data, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
            }

            if (itemId.HasValue && !isChecked.HasValue)
            {
                data = data.GetTreeByParentId(itemId.Value).ToList();
                _memoryCache.Set(cacheId, data, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
            }

            if (isChecked.HasValue)
            {
                data = data.CheckBoxAction(itemId.Value, isChecked.Value).ToList();
                _memoryCache.Set(cacheId, data, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
            }

            return PartialView("FunctionTreeEdit_Read", data.Where(a => a.IsVisible).OrderBy(a => a.TreeId).ToList());
        }
    }
}
