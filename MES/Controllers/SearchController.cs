using MES.Mvc.Models;
using MES.Application.Library.Extenstions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;
using MES.Application.Library.Enums;
using MES.Application.Interfaces.System;
using MES.Application.Interfaces;
using MES.Application.ViewModels.System;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using AutoMapper;
using MES.Application.Library.Models;
using MES.Application.Web.Extensions;
using Microsoft.Extensions.Localization;
using MES.Mvc.Helpers;
using MES.Domain.Base.Interfaces;
using Microsoft.AspNetCore.SignalR;
using MES.Hubs;

namespace MES.Mvc.Controllers
{
    public class SearchController : BaseController
    {
        private readonly IMemoryCache _memoryCache;
        private readonly IDistributedCache _distributedCache;
        private readonly ISystemUserService _userService;
        private readonly IAdvancedSearchService _advancedSearch;
        private readonly IMapper _autoMapper;
        private readonly ISystemLoginSliderService _loginSliderService;
        private readonly ISystemLanguageService _systemLanguageService;
        private readonly ISystemTranslateService _systemTranslateService;

        private readonly IStringLocalizer<ViewResource> _viewLocalizer;

        public SearchController(IUnitOfWork unitOfWork, IHubContext<SystemHub> systemHub, IMemoryCache memoryCache, IDistributedCache distributedCache, ISystemUserService userService, IAdvancedSearchService advancedSearch, IMapper autoMapper, IStringLocalizer<MessageResource> localizer, ISystemLoginSliderService loginSliderService, ISystemLanguageService systemLanguageService, ISystemTranslateService systemTranslateService, IStringLocalizer<ViewResource> viewLocalizer)
        : base(unitOfWork, systemHub, localizer)
        {
            _memoryCache = memoryCache;
            _distributedCache = distributedCache;
            _userService = userService;
            _advancedSearch = advancedSearch;
            _autoMapper = autoMapper;
            _loginSliderService = loginSliderService;
            _systemLanguageService = systemLanguageService;
            _systemTranslateService = systemTranslateService;
            _viewLocalizer = viewLocalizer;
        }

        [HttpPost("/get-enum-values")]
        [ResponseCache(Duration = 1800)]
        public async Task<IActionResult> EnumValues(string enumName)
        {
            var cachedDataString = await _distributedCache.GetStringAsync(DistributedCacheIds.SystemEnums.ToString());
            var cachedData = JsonConvert.DeserializeObject<List<EnumWithValueCollectionModel>>(cachedDataString);
            var data = cachedData.Where(a => a.Name.Equals(enumName)).Select(a => a.EnumValues).FirstOrDefault();

            if (data == null)
                return StatusCode(404);

            var res = new List<EnumNameValuePairVM>();
            foreach (var item in data)
            {
                res.Add(new EnumNameValuePairVM { Name = _viewLocalizer[item.EnumValName], Value = item.EnumValValue });
            }
            return Json(res.OrderBy(a => a.Value));
        }

        [HttpPost("/advanced-search")]
        public async Task<IActionResult> AdvancedSearchContent(string modelName, string type)
        {
            var models = _memoryCache.Get<List<SystemSearchModelsCacheModel>>(MemoryCacheIds.SystemSearchModel.ToString());
            var data = models.Where(a => a.Name.ToLower().Equals(modelName.ToLower())).FirstOrDefault();

            if (data == null) return NotFound();

            data.Properties = data.Properties.ToList();
            var defaultColumn = data.Properties.Single(a => a.Name.Equals(data.DefaultSelectedProperty));
            if (defaultColumn.RelationType.Equals(SystemModelPropertyRelationType.None) && (defaultColumn.Type.ToLower().Contains("|enum") || defaultColumn.Type.ToLower().Contains("|commaseparatedenum")))
            {
                var cachedEnumDataString = await _distributedCache.GetStringAsync(DistributedCacheIds.SystemEnums.ToString());
                var cachedEnumData = JsonConvert.DeserializeObject<List<EnumWithValueCollectionModel>>(cachedEnumDataString);
                var enumData = cachedEnumData.Where(a => a.Name.Equals(defaultColumn.Type.Replace("|enum", ""))).Select(a => a.EnumValues).FirstOrDefault();

                var enumValues = _autoMapper.Map<List<SystemEnumValueModel>, List<EnumNameValuePairViewModel>>(enumData);

                ViewData["EnumValues"] = enumValues;
            }

            string partialName = "_AdvancedSearchInRelation";
            if (type == "initial")
                partialName = "_AdvancedSearch";

            return PartialView(partialName, data);
        }

        [HttpPost]
        public async Task<IActionResult> SystemLoginSlider(PagedListRequestModel request)
        {
            request.SortBy = string.IsNullOrWhiteSpace(request.SortBy) ? "Id" : request.SortBy;
            request.SortType = string.IsNullOrWhiteSpace(request.SortType) ? "desc" : request.SortType;
            
            var data = await _loginSliderService.GetRawList(_advancedSearch.MakeQuery(request.Input, "SystemLoginSlider"));

            ViewData["Response"] = new SearchDataResponseModel()
            {
                Input = string.Join(";;;", request.Input),
                SortBy = request.SortBy,
                SortType = request.SortType
            };

            return PartialView(data.AsQueryable().OrderBy(request.SortBy, request.SortType).ToList());
        }

        [HttpPost]
        public async Task<IActionResult> SystemLanguage(PagedListRequestModel request)
        {
            request.SortBy = string.IsNullOrWhiteSpace(request.SortBy) ? "Id" : request.SortBy;
            request.SortType = string.IsNullOrWhiteSpace(request.SortType) ? "desc" : request.SortType;

            var data = await _systemLanguageService.GetRawList(_advancedSearch.MakeQuery(request.Input, "SystemLanguage"));

            ViewData["Response"] = new SearchDataResponseModel()
            {
                Input = string.Join(";;;", request.Input),
                SortBy = request.SortBy,
                SortType = request.SortType
            };

            return PartialView(data.AsQueryable().OrderBy(request.SortBy, request.SortType).ToList());
        }

        #region SystemUser
        [HttpPost]
        public async Task<IActionResult> SystemUserListSearchModel(PagedListRequestModel request)
        {
            ViewData["Data"] = await _userService.SystemUserListSearch(request, "RegisterDate", "desc");

            return PartialView();
        }
        #endregion

        #region SystemTranslate
        //[HttpPost]
        //public async Task<IActionResult> SystemTranslateAutoComplete(string keyword)
        //{
        //    var properties = await
        //        (from a in db.SystemSearchModel
        //         join b in db.SystemSearchModelProperties on a.Id equals b.SystemSearchModelId
        //         where b.AutoCompleteStatus
        //         select b.Name)
        //        .AsNoTracking().ToListAsync();

        //    var query = AutoCompleteQueryBuilder.Build("SystemTranslate", keyword, "Id", properties);

        //    var data = await db.SystemTranslate.FromSqlRaw(query).Include(a => a.SystemLanguage).Select(a => new { a.Key, a.Value, a.SystemLanguage.Name }).Take(30).ToListAsync();

        //    return Json(
        //        new
        //        {
        //            Columns = new
        //            {
        //                Col1 = _localizer["Key"],
        //                Col2 = _localizer["Value"],
        //                Col3 = _localizer["Language"]
        //            },
        //            Data = data
        //        });
        //}

        [HttpPost]
        public async Task<IActionResult> SystemTranslateSearchModel(PagedListRequestModel request)
        {
            var data = await _systemTranslateService.GetManagementData(request, _advancedSearch.MakeQuery(request.Input, "SystemTranslate"));

            ViewData["Data"] = data;

            return PartialView("SystemTranslate");
        }

        [HttpPost]
        public IActionResult SystemTranslateCache(PagedListRequestModel request, string cacheId)
        {
            if (string.IsNullOrEmpty(cacheId))
                return BadRequest();

            request = _advancedSearch.ProccessRequest(request, "Id", "desc");

            var cachedData = _memoryCache.Get<FormViewModel>(cacheId);

            var data = cachedData.SystemTranslateList.AsQueryable().Where(_advancedSearch.MakeWhereCondition(request.Input, "SystemTranslate"))
                .OrderBy(request.SortBy, request.SortType).ToPagedList(request);

            ViewData["Data"] = data;

            return PartialView("SystemTranslate");
        }

        #endregion

        [HttpPost]
        public IActionResult TemplateSystemTranslateVMCache(PagedListRequestModel request, string cacheId)
        {
            if (string.IsNullOrEmpty(request.CacheId))
                return BadRequest();

            request = _advancedSearch.ProccessRequest(request, "Id", "desc");

            var cachedData = _memoryCache.Get<ParentChildViewModel>(request.CacheId);

            var data = cachedData.SystemTranslateList.AsQueryable().Where(_advancedSearch.MakeWhereCondition(request.Input, "SystemTranslate"))
                .OrderBy(request.SortBy, request.SortType).ToPagedList(request);

            ViewData["Data"] = data;
            ViewData["CacheId"] = cacheId;

            return PartialView();
        }

        [HttpPost]
        public IActionResult TemplateSystemHelpVMCache(PagedListRequestModel request, string cacheId)
        {
            if (string.IsNullOrEmpty(request.CacheId))
                return BadRequest();

            request = _advancedSearch.ProccessRequest(request, "Id", "desc");

            var cachedData = _memoryCache.Get<ParentChildViewModel>(request.CacheId);

            var data = cachedData.SystemHelpList.AsQueryable().Where(_advancedSearch.MakeWhereCondition(request.Input, "SystemHelp"))
                .OrderBy(request.SortBy, request.SortType).ToPagedList(request);

            ViewData["Data"] = data;
            ViewData["CacheId"] = cacheId;

            return PartialView();
        }
    }
}
