using Helpers;
using MES.Application.Interfaces;
using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Application.ViewModels.Template;
using MES.Application.Web.Extensions;
using MES.Application.Web.Helpers;
using MES.Application.Web.Interfaces;
using MES.Domain.Base.Interfaces;
using MES.Domain.Models;
using MES.Hubs;
using MES.Infra.Data.Context;
using MES.Mvc.Helpers;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Mvc.Controllers
{
    public class TemplateController : BaseController
    {
        private readonly ApplicationDbContext db;
        private readonly ISystemLanguageService _languageService;
        private readonly ISystemTranslateService _translateService;
        private readonly ISystemHelpService _helpService;
        private readonly IMemoryCache _memoryCache;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IViewEngineService _viewEngineService;
        private readonly MemoryCacheEntryOptions options = new() { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(20) };

        public TemplateController(
            ApplicationDbContext context,
            IHubContext<SystemHub> systemHub,
            IUnitOfWork uow,
            ISystemLanguageService languageService,
            ISystemTranslateService translateService,
            ISystemHelpService helpService,
            IMemoryCache memoryCache,
            GenerateViewNotification notification,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<MessageResource> localizer,
            IViewEngineService viewEngineService) : base(uow, systemHub, localizer)
        {
            db = context;
            _languageService = languageService;
            _translateService = translateService;
            _helpService = helpService;
            _memoryCache = memoryCache;
            _notification = notification;
            _userManager = userManager;
            _localizer = localizer;
            _viewEngineService = viewEngineService;
        }

        public IActionResult DiscardEditForm(string id)
        {
            if (_memoryCache.TryGetValue(id, out object cache))
                _memoryCache.Remove(id);

            return RedirectToAction(nameof(List));
        }

        public async Task<IActionResult> List(int? p, int? size)
        {
            var pageNumber = p ?? 1;
            var pageSize = size ?? 15;

            ViewData["Data"] = await _languageService.Get(pageNumber, pageSize); 
            ViewData["Html"] = await _viewEngineService.RenderViewToStringAsync(ControllerContext, ViewData, "~/Views/Template/List.cshtml", new SystemLanguageViewModel(), ViewEngineDataCacheLocation.None);
            return View("View");
        }

        //#region EditForm
        //[HttpGet("{controller}/{action}/{rowId}")]
        //public async Task<IActionResult> EditForm(string rowId)
        //{
        //    if (string.IsNullOrWhiteSpace(rowId))
        //        return BadRequest();

        //    var item = await db.SystemLanguage.FirstOrDefaultAsync(a => a.RowId.Equals(rowId));

        //    if (item == null)
        //        return NotFound();

        //    //checking cached data existance
        //    string cacheId = rowId + "-edit-form";
        //    if (_memoryCache.TryGetValue(cacheId, out FormViewModel cachedData))
        //    {
        //        ViewData["ViewModel"] = cachedData;
        //        return View(cachedData.SystemLanguage);
        //    }

        //    GetCultures cultures = new();

        //    var model = new FormViewModel
        //    {
        //        CacheId = cacheId,
        //        Cultures = cultures.GetAll().OrderBy(a => a.Name).ToList(),
        //        SystemLanguage = item,
        //        SystemTranslatesChangedId = new List<long>(),
        //        SystemTranslateList = await db.SystemTranslate.Include(a => a.SystemLanguage).ToListAsync()
        //    };

        //    model.SystemTranslates = model.SystemTranslateList.Where(a => a.LanguageId.Equals(item.Id)).OrderByDescending(a => a.Id).ToPagedList(1, 15);
        //    model.SystemTranslates.SearchDataResponse = new SearchDataResponseModel
        //    {
        //        SortBy = "Id",
        //        SortType = "desc",
        //        Input = _advancedSearch.MakeSearchString(AdvancedSearchGlue.Initial, "readonly", "SystemLanguage", SystemModelPropertyRelationType.One, "SystemLanguage", true, "eq", item.Id.ToString()),
        //        TargetControllerForEditUrl = "Template"
        //    };

        //    ViewData["ViewModel"] = model;

        //    _memoryCache.Set(model.CacheId, model, options);

        //    return View(model.SystemLanguage);
        //}

        //[HttpPost]
        //public async Task<IActionResult> EditForm(SystemLanguage input, string CacheId)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(_localizer["The operation was not successful. Details: Form validation error, please review posted data."].ToString());

        //    var item = await db.SystemLanguage.FindAsync(input.Id);
        //    item.Name = input.Name;
        //    item.NativeName = input.NativeName;
        //    item.RegionShortName = input.RegionShortName;
        //    item.IsActive = input.IsActive;

        //    if (_memoryCache.TryGetValue(CacheId, out FormViewModel cachedData))
        //    {
        //        if (cachedData.SystemTranslatesChangedId.Any())
        //        {
        //            var cachedSystemTranslates = cachedData.SystemTranslateList;
        //            var data = await db.SystemTranslate.Where(a => cachedData.SystemTranslatesChangedId.Distinct().Contains(a.Id)).ToListAsync();
        //            foreach (var systemTranslate in data)
        //            {
        //                var cachedSystemTranslate = cachedSystemTranslates.Single(a => a.Id.Equals(systemTranslate.Id));
        //                systemTranslate.Key = cachedSystemTranslate.Key;
        //                systemTranslate.Value = cachedSystemTranslate.Value;
        //                systemTranslate.LastModifiedDateTime = DateTime.Now;
        //            }
        //        }
        //    }

        //    //try
        //    //{
        //    //    await db.SaveChangesAsync();
        //    //}
        //    //catch (Exception e)
        //    //{
        //    //    return StatusCode(500, e.Message);
        //    //}

        //    return Ok(_localizer["The operation was successful."].ToString());
        //}

        //[HttpGet]
        //public IActionResult CreateSystemTranslate(long id)
        //{
        //    ViewData["LanguageId"] = id;
        //    return PartialView("~/Views/Template/Create/SystemTranslate.cshtml");
        //}

        //[HttpPost]
        //public IActionResult CreateSystemTranslate(SystemTranslate s)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(_localizer["The operation was not successful. Details: Form validation error, please review posted data."].ToString());

        //    db.Add(s);

        //    //try
        //    //{
        //    //    await db.SaveChangesAsync();
        //    //}
        //    //catch (Exception e)
        //    //{
        //    //    return StatusCode(500, e.Message);
        //    //}

        //    return Ok(_localizer["The operation was successful."].ToString());
        //}

        //[HttpGet]
        //public IActionResult EditSystemTranslate(string id, string cacheId)
        //{
        //    ViewData["CacheId"] = cacheId;
        //    var cachedData = _memoryCache.Get<FormViewModel>(cacheId);

        //    return PartialView("~/Views/Template/Edit/SystemTranslate.cshtml", cachedData.SystemTranslateList.FirstOrDefault(a => a.RowId.Equals(id)));
        //}

        //[HttpPost]
        //public IActionResult EditSystemTranslate(SystemTranslate s, string CacheId)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(_localizer["The operation was not successful. Details: Form validation error, please review posted data."].ToString());

        //    var cachedData = _memoryCache.Get<FormViewModel>(CacheId);

        //    var item = cachedData.SystemTranslateList.Single(a => a.Id.Equals(s.Id));

        //    item.Key = s.Key;
        //    item.LastModifiedDateTime = DateTime.Now;
        //    item.Type = s.Type;
        //    item.Value = s.Value;

        //    cachedData.SystemTranslatesChangedId.Add(item.Id);

        //    _memoryCache.Set(CacheId, cachedData);

        //    return Json(new { message = _localizer["The operation was successful."].ToString(), status = "success" });
        //}
        //#endregion

        public IActionResult TabbedForm()
        {
            GetCultures cultures = new();
            ViewData["CultureList"] = cultures.GetAll().OrderBy(a => a.Name).ToList();

            return View(db.SystemLanguage.Find(1L));
        }

        [HttpGet("{controller}/{action}/{rowId}")]
        public async Task<IActionResult> ParentChild(string rowId)
        {
            if (string.IsNullOrWhiteSpace(rowId))
                return BadRequest();

            var item = await _languageService.Find(rowId);

            if (item == null)
                return NotFound();

            //checking cached data existance
            string cacheId = rowId + "-parent-child";
            if (_memoryCache.TryGetValue(cacheId, out ParentChildViewModel cachedData))
            {
                ViewData["ViewModel"] = cachedData;
                return View(cachedData.SystemLanguage);
            }

            var model = new ParentChildViewModel
            {
                CacheId = cacheId,
                Cultures = new List<TemplateCultureModel>(),
                SystemLanguage = item,
                SystemTranslateList = await _translateService.GetSystemTranslatesVM(),
                SystemHelpList = await _helpService.GetSystemHelpVMs()
            };

            GetCultures cultures = new();
            foreach (var culture in cultures.GetAll())
            {
                model.Cultures.Add(new TemplateCultureModel
                {
                    DisplayName = culture.DisplayName,
                    EnglishName = culture.EnglishName,
                    Name = culture.Name,
                    NativeName = culture.NativeName,
                    TwoLetterISOLanguageName = culture.TwoLetterISORegionName,
                    TwoLetterISORegionName = culture.TwoLetterISORegionName
                });
            }

            model.SystemTranslates = model.SystemTranslateList.Where(a => a.LanguageId.Equals(item.Id)).OrderByDescending(a => a.Id).ToPagedList(1, 15);
            model.SystemTranslates.SearchDataResponse = new SearchDataResponseModel
            {
                SortBy = "Id",
                SortType = "desc",
                Input = MakeGlobalSearchReadOnlyCondition(new List<ItemsModel> { new ItemsModel { Column = "LanguageId", ColumnType = "long", ConditionType = "1", Keyword = item.Id.ToString(), Operator = "eq", Status = "1", RelationType = (int)SystemModelPropertyRelationType.None } }), 
                TargetControllerForEditUrl = "Template"
            };

            ViewData["ViewModel"] = model;

            _memoryCache.Set(model.CacheId, model, options);

            ViewData["Html"] = await _viewEngineService.RenderViewToStringAsync(ControllerContext, ViewData, "~/Views/Template/ParentChild.cshtml", model.SystemLanguage, ViewEngineDataCacheLocation.None);
            return View("View");
        }

        [HttpPost]
        public async Task<IActionResult> ParentChild(SystemLanguageViewModel input, string cacheId)
        {
            var messages = new List<PresentationNotifierModel>();

            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }

            messages.AddRange(await _languageService.Update(input));

            if (_memoryCache.TryGetValue(cacheId, out ParentChildViewModel cachedData))
            {
                var createdSystemTranslates = cachedData.SystemTranslateList.Where(a => a.RowState.Equals(ChangeTrackerState.Created)).ToList();
                var editedSystemTranslates = cachedData.SystemTranslates.Where(a => a.RowState.Equals(ChangeTrackerState.Edited)).ToList();

                var createdSystemHelps = cachedData.SystemHelpList.Where(a => a.RowState.Equals(ChangeTrackerState.Created)).ToList();
                var editedSystemHelps = cachedData.SystemHelpList.Where(a => a.RowState.Equals(ChangeTrackerState.Edited)).ToList();

                if (createdSystemTranslates.Any())
                    foreach (var cst in createdSystemTranslates)
                    {
                        messages.AddRange(await _translateService.Create(new SystemTranslateViewModel
                        {
                            Key = cst.Key,
                            LanguageId = cst.LanguageId.Value,
                            Type = cst.Type,
                            Value = cst.Value
                        }));
                    }

                if (editedSystemTranslates.Any())
                {
                    var systemTranslates = await _translateService.GetSystemTranslates(editedSystemTranslates.Select(a => a.Id).ToList());

                    foreach (var est in editedSystemTranslates)
                    {
                        var st = systemTranslates.Single(a => a.Id.Equals(est.Id));
                        st.Key = est.Key;
                        st.Value = est.Value;
                        st.LastModifiedDateTime = DateTime.Now;
                        st.Type = est.Type;
                    }

                    messages.AddRange(await _translateService.UpdateRange(systemTranslates.AsEnumerable()));
                }

                string userId = _userManager.GetUserId(User);
                if (createdSystemHelps.Any())
                    foreach (var csh in createdSystemHelps)
                    {
                        messages.AddRange(await _helpService.Create(new SystemHelpViewModel
                        {
                            Content = csh.Content,
                            UserId = userId,
                            SystemTranslateId = csh.SystemTranslateId
                        }));
                    }

                if (editedSystemHelps.Any())
                {
                    var systemHelps = await _helpService.Get(editedSystemHelps.Select(a => a.Id).ToList());

                    foreach (var esh in editedSystemHelps)
                    {
                        var sh = systemHelps.Single(a => a.Id.Equals(esh.Id));

                        sh.Content = esh.Content;
                        sh.UserId = userId;
                    }

                    messages.AddRange(await _helpService.UpdateRange(systemHelps.AsEnumerable()));
                }
            }

            try
            {
                await SaveChanges();
                TempData.Put("Notification", _notification.GlobalSuccess());

                _memoryCache.Remove(cacheId);
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }

            return RedirectToAction(nameof(ParentChild), new { rowId = input.RowId });
        }

        [HttpGet]
        public async Task<IActionResult> CreateSystemTranslateVM(string cacheId)
        {
            var cachedData = _memoryCache.Get<ParentChildViewModel>(cacheId);
            ViewData["CacheId"] = cacheId;
            return Ok(await _viewEngineService.RenderPartialToStringAsync(ControllerContext, ViewData, "~/Views/Template/Create/SystemTranslateVM.cshtml", new TemplateSystemTranslateViewModel
            {
                LanguageId = cachedData.SystemLanguage.Id,
                LanguageName = cachedData.SystemLanguage.Name,
                RegionShortName = cachedData.SystemLanguage.RegionShortName
            }, ViewEngineDataCacheLocation.None));
        }

        [HttpPost]
        public IActionResult CreateSystemTranslateVM(TemplateSystemTranslateViewModel s, string cacheId)
        {
            if (!ModelState.IsValid)
                return BadRequest(_localizer["The operation was not successful. Details: Form validation error, please review posted data."].ToString());

            var cachedData = _memoryCache.Get<ParentChildViewModel>(cacheId);

            var item = new TemplateSystemTranslateViewModel
            {
                Id = cachedData.SystemTranslateList.Max(a => a.Id) + 1,
                Key = s.Key,
                LanguageId = s.LanguageId,
                LanguageName = s.LanguageName,
                RegionShortName = s.RegionShortName,
                RowState = ChangeTrackerState.Created,
                RowId = Guid.NewGuid().ToString(),
                Type = s.Type,
                Value = s.Value
            };

            cachedData.SystemTranslateList.Add(item);
            var searchData = cachedData.SystemTranslates.SearchDataResponse;
            cachedData.SystemTranslates = cachedData.SystemTranslateList.Where(a => a.LanguageId.Equals(item.Id)).OrderByDescending(a => a.Id).ToPagedList(1, cachedData.SystemTranslates.PageSize);
            cachedData.SystemTranslates.SearchDataResponse = searchData;


            _memoryCache.Set(cacheId, cachedData);

            return Json(new { message = _localizer["The operation was successful."].ToString(), status = "success" });
        }

        [HttpGet]
        public async Task<IActionResult> EditSystemTranslateVM(string cacheId, string rowId)
        {
            ViewData["CacheId"] = cacheId;
            var cachedData = _memoryCache.Get<ParentChildViewModel>(cacheId);
            var item = cachedData.SystemTranslateList.FirstOrDefault(a => a.RowId.Equals(rowId));

            var help = cachedData.SystemHelpList.Where(a => a.SystemTranslateId.Equals(item.Id)).OrderByDescending(a => a.Id).ToPagedList(1, 15);
            help.SearchDataResponse = new SearchDataResponseModel
            {
                SortBy = "Id",
                SortType = "desc",
                Input = MakeGlobalSearchReadOnlyCondition(new List<ItemsModel> { new ItemsModel { Column = "SystemTranslate", ColumnType = "SystemTranslate", ConditionType = "1", Keyword = item.Id.ToString(), Operator = "eq", Status = "1", RelationType = (int)SystemModelPropertyRelationType.One } }),
                TargetControllerForEditUrl = "Template"
            };
            ViewData["SystemHelps"] = help;

            return Ok(await _viewEngineService.RenderPartialToStringAsync(ControllerContext, ViewData, "~/Views/Template/Edit/SystemTranslateVM.cshtml", item, ViewEngineDataCacheLocation.None));
        }

        [HttpPost]
        public IActionResult EditSystemTranslateVM(TemplateSystemTranslateViewModel s, string cacheId)
        {
            if (!ModelState.IsValid)
                return BadRequest(_localizer["The operation was not successful. Details: Form validation error, please review posted data."].ToString());

            var cachedData = _memoryCache.Get<ParentChildViewModel>(cacheId);

            var item = cachedData.SystemTranslateList.Single(a => a.Id.Equals(s.Id));

            item.Key = s.Key;
            item.Type = s.Type;
            item.Value = s.Value;
            if (!item.RowState.Equals(ChangeTrackerState.Created))
                item.RowState = ChangeTrackerState.Edited;

            _memoryCache.Set(cacheId, cachedData);

            return Json(new { message = _localizer["The operation was successful."].ToString(), status = "success" });
        }

        //[HttpPost]
        //public IActionResult GetHelpHistory(string translateRowId, string cacheId)
        //{
        //    var cachedData = _memoryCache.Get<ParentChildViewModel>(cacheId);
        //    var systemTranslate = cachedData.SystemTranslateList.FirstOrDefault(a => a.RowId.Equals(translateRowId));

        //    return PartialView("_SystemHelpHistory", cachedData.SystemHelps.Where(a => a.SystemTranslateId.Equals(systemTranslate.Id)).OrderBy(a => a.ValidFrom).ToList());
        //}

        [HttpGet]
        public async Task<IActionResult> CreateSystemHelp(string cacheId, string translateRowId)
        {
            ViewData["CacheId"] = cacheId;
            var cachedData = _memoryCache.Get<ParentChildViewModel>(cacheId);

            var systemTranslate = cachedData.SystemTranslateList.FirstOrDefault(a => a.RowId.Equals(translateRowId));
            return Ok(await _viewEngineService.RenderPartialToStringAsync(ControllerContext, ViewData, "~/Views/Template/Create/SystemHelp.cshtml", new TemplateSystemHelpVM
            {
                SystemTranslateId = systemTranslate.Id
            }, ViewEngineDataCacheLocation.None));
        }

        [HttpPost]
        public IActionResult CreateSystemHelp(TemplateSystemHelpVM s, string cacheId)
        {
            if (!ModelState.IsValid)
                return BadRequest(_localizer["The operation was not successful. Details: Form validation error, please review posted data."].ToString());

            var cachedData = _memoryCache.Get<ParentChildViewModel>(cacheId);

            var lastItem = cachedData.SystemHelpList.SingleOrDefault(a => a.SystemTranslateId.Equals(s.SystemTranslateId) && !a.ValidTo.HasValue);
            if (lastItem != null)
            {
                if (lastItem.Content.Equals(s.Content))
                    return BadRequest(_localizer["Your content is duplicate."].ToString());

                lastItem.ValidTo = DateTime.Now;
            }

            var item = new TemplateSystemHelpVM
            {
                Id = cachedData.SystemHelpList.Any() ? cachedData.SystemHelpList.Max(a => a.Id) + 1 : 1,
                Content = s.Content,
                RowId = Guid.NewGuid().ToString(),
                RowState = ChangeTrackerState.Created,
                SystemTranslateId = s.SystemTranslateId,
                ValidFrom = DateTime.Now
            };

            cachedData.SystemHelpList.Add(item);

            ViewData["CacheId"] = cacheId;
            ViewData["TranslateRowId"] = cachedData.SystemTranslateList.Single(a => a.Id.Equals(s.SystemTranslateId)).RowId;


            var searchData = cachedData.SystemHelps.SearchDataResponse;
            var help = cachedData.SystemHelpList.Where(a => a.SystemTranslateId.Equals(s.SystemTranslateId)).OrderByDescending(a => a.Id).ToPagedList(cachedData.SystemHelps.PageNumber, cachedData.SystemHelps.PageSize);
            cachedData.SystemHelps.SearchDataResponse = searchData;

            _memoryCache.Set(cacheId, cachedData);

            ViewData["SystemHelps"] = help;

            return PartialView("~/Views/Template/_SystemHelp.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> EditSystemHelp(string cacheId, string rowId)
        {
            ViewData["CacheId"] = cacheId;
            var cachedData = _memoryCache.Get<ParentChildViewModel>(cacheId);

            return Ok(await _viewEngineService.RenderPartialToStringAsync(ControllerContext, ViewData, "~/Views/Template/Edit/SystemHelp.cshtml",
                cachedData.SystemHelpList.FirstOrDefault(a => a.RowId.Equals(rowId)), ViewEngineDataCacheLocation.None));
        }

        [HttpPost]
        public IActionResult EditSystemHelp(TemplateSystemHelpVM s, string cacheId)
        {
            if (!ModelState.IsValid)
                return BadRequest(_localizer["The operation was not successful. Details: Form validation error, please review posted data."].ToString());

            var cachedData = _memoryCache.Get<ParentChildViewModel>(cacheId);

            var item = cachedData.SystemHelpList.Single(a => a.Id.Equals(s.Id));

            item.Content = s.Content;
            item.UserId = _userManager.GetUserId(User);
            item.RowState = ChangeTrackerState.Edited;

            _memoryCache.Set(cacheId, cachedData);

            return Json(new { message = _localizer["The operation was successful."].ToString(), status = "success" });
        }

        //[HttpPost]
        //public IActionResult ParentChildSystemTranslate_Search(PagedListRequestModel request, string cacheId)
        //{
        //    if (string.IsNullOrEmpty(request.CacheId))
        //        return BadRequest();

        //    request = _advancedSearch.ProccessRequest(request, "Id", "desc");

        //    var cachedData = _memoryCache.Get<ParentChildViewModel>(request.CacheId);

        //    var data = cachedData.SystemTranslateList.AsQueryable().Where(_advancedSearch.MakeWhereCondition(request.Input, "TemplateSystemTranslateSearchModel"))
        //        .OrderBy(request.SortBy, request.SortType).ToPagedList(request);

        //    ViewData["Data"] = data;
        //    ViewData["CacheId"] = cacheId;

        //    return PartialView();
        //}
    }
}
