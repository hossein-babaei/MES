using MES.Extenstions;
using MES.Infra.Data.Context;
using MES.Mvc.Models;
using MES.Application.Library.Extenstions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;
using MES.Application.Library.Enums;
using MES.Domain.Models;
using MES.Application.Interfaces.System;
using MES.Application.Interfaces;
using MES.Domain.Base.Interfaces;
using MES.Application.ViewModels.System;
using MES.Application.Library.Extensions;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace MES.Mvc.Controllers
{
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IMemoryCache _memoryCache;
        private readonly IDistributedCache _distributedCache;
        private readonly ISystemUserService _userService;
        private readonly IAdvancedSearchService _advancedSearch;
        private readonly IMapper _autoMapper;

        public SearchController(ApplicationDbContext context, IMemoryCache memoryCache, IDistributedCache distributedCache, ISystemUserService userService, IAdvancedSearchService advancedSearch, IMapper autoMapper)
        {
            db = context;
            _memoryCache = memoryCache;
            _distributedCache = distributedCache;
            _userService = userService;
            _advancedSearch = advancedSearch;
            _autoMapper = autoMapper;
        }

        [HttpPost("/get-enum-values")]
        [ResponseCache(Duration = 1800)]
        public async Task<IActionResult> EnumValues(string enumName)
        {
            var cachedDataString = await _distributedCache.GetStringAsync(DistributedCacheIds.SystemEnums.ToString());
            var cachedData = JsonConvert.DeserializeObject<List<EnumWithValueCollectionViewModel>>(cachedDataString);
            var data = cachedData.Where(a => a.Name.Equals(enumName)).Select(a => a.EnumValues).FirstOrDefault();

            if (data == null)
                return StatusCode(404);

            var res = new List<EnumNameValuePairVM>();
            foreach (var item in data)
            {
                res.Add(new EnumNameValuePairVM { Name = item.EnumValName, Value = item.EnumValValue });
            }
            return Json(res.OrderBy(a => a.Value));
        }

        [HttpPost("/advanced-search")]
        public async Task<IActionResult> AdvancedSearchContent(string modelName, string type)
        {
            var cachedDataString = await _distributedCache.GetStringAsync(DistributedCacheIds.SystemModels.ToString());
            var cachedData = JsonConvert.DeserializeObject<List<SystemModelWithPropetiesForCacheViewModel>>(cachedDataString);
            var data = cachedData.Where(a => a.Name.ToLower().Equals(modelName.ToLower())).FirstOrDefault();

            if (data == null) return NotFound();

            data.Properties = data.Properties.Where(a => a.SearchVisibility).ToList();
            var defaultColumn = data.Properties.Single(a => a.Name.Equals(data.DefaultSelectedProperty));
            if (defaultColumn.RelationType.Equals(SystemModelPropertyRelationType.None) && defaultColumn.Type.Contains("|enum"))
            {
                var cachedEnumDataString = await _distributedCache.GetStringAsync(DistributedCacheIds.SystemEnums.ToString());
                var cachedEnumData = JsonConvert.DeserializeObject<List<EnumWithValueCollectionViewModel>>(cachedDataString);
                var enumData = cachedEnumData.Where(a => a.Name.Equals(defaultColumn.Type.Replace("|enum", ""))).Select(a => a.EnumValues).FirstOrDefault();

                var enumValues = _autoMapper.Map<List<SystemEnumValueViewModel>, List<EnumNameValuePairViewModel>>(enumData);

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

            var data = await db.SystemLoginSlider.FromSqlRaw(_advancedSearch.MakeQuery(request.Input, "SystemLoginSlider")).OrderBy(request.SortBy, request.SortType).ToListAsync();

            ViewData["Response"] = new SearchDataResponseModel()
            {
                Input = string.Join(";;;", request.Input),
                SortBy = request.SortBy,
                SortType = request.SortType
            };

            return PartialView(data);
        }

        [HttpPost]
        public async Task<IActionResult> SystemLanguage(PagedListRequestModel request)
        {
            request.SortBy = string.IsNullOrWhiteSpace(request.SortBy) ? "Id" : request.SortBy;
            request.SortType = string.IsNullOrWhiteSpace(request.SortType) ? "desc" : request.SortType;

            var data = await db.SystemLanguage.FromSqlRaw(_advancedSearch.MakeQuery(request.Input, "SystemLanguage")).OrderBy(request.SortBy, request.SortType).ToListAsync();

            ViewData["Response"] = new SearchDataResponseModel()
            {
                Input = string.Join(";;;", request.Input),
                SortBy = request.SortBy,
                SortType = request.SortType
            };

            return PartialView(data);
        }

        #region SystemUser
        [HttpPost]
        public async Task<IActionResult> SystemUserListViewModel(PagedListRequestModel request)
        {
            ViewData["Data"] = await _userService.SystemUserListSearch(request, "RegisterDate", "desc");

            return PartialView();
        }
        #endregion

        #region SystemTranslate
        [HttpPost]
        public async Task<IActionResult> SystemTranslate(PagedListRequestModel request)
        {
            request = _advancedSearch.ProccessRequest(request, "Id", "desc");

            var data = await db.SystemTranslate.FromSqlRaw(_advancedSearch.MakeQuery(request.Input, "SystemTranslate")).Include(a => a.SystemLanguage)
                .OrderBy(request.SortBy, request.SortType).ToPagedListAsync(request);

            ViewData["Data"] = data;

            return PartialView();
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

            return PartialView(nameof(SystemTranslate));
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


        #region Tree

        [HttpPost]
        public IActionResult SystemSecurityUserPermissionTreeViewModel(PagedListRequestModel request, string cacheId)
        {
            if (string.IsNullOrEmpty(request.CacheId))
                return BadRequest();

            request = _advancedSearch.ProccessRequest(request, "Id", "desc");

            List<SystemSecurityUserPermissionTreeViewModel> searchData = new();


            if (!_memoryCache.TryGetValue("search-" + cacheId, out List<SystemSecurityUserPermissionTreeViewModel> cachedData))
            {
                _memoryCache.Set("search-" + cacheId, cachedData, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromHours(2) });
                _memoryCache.Set("searchKey-" + cacheId, request, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromHours(2) });
            }

            if (!((PagedListRequestModel)_memoryCache.Get("searchKey-" + cacheId)).Equals(request))
            {
                _memoryCache.Set("search-" + cacheId, cachedData, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromHours(2) });
                _memoryCache.Set("searchKey-" + cacheId, request, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromHours(2) });
            }

            searchData = (List<SystemSecurityUserPermissionTreeViewModel>)_memoryCache.Get("search-" + cacheId);

            var searchIds = searchData.AsQueryable().Where(_advancedSearch.MakeWhereCondition(request.Input, "SystemSecurityUserPermissionTreeViewModel")).Select(o => o.Id).ToList();
            searchData = searchData.GetSearchTree(searchIds).ToList();
            request.PageSize = searchData.Count();

            _memoryCache.Set("search-" + cacheId, searchData, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromHours(2) });


            IPagedList<SystemSecurityUserPermissionTreeViewModel> result = searchData.ToPagedList(request);

            ViewData["Data"] = result;
            ViewData["CacheId"] = cacheId;

            return PartialView();
        }
        #endregion

    }
}
