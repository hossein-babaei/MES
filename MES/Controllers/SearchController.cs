using Helpers.Controller;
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

namespace MES.Mvc.Controllers
{
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IMemoryCache _memoryCache;

        public SearchController(ApplicationDbContext context, IMemoryCache memoryCache)
        {
            db = context;
            _memoryCache = memoryCache;
        }

        [HttpPost("/get-enum-values")]
        [ResponseCache(Duration = 1800)]
        public async Task<IActionResult> EnumValues(string enumName)
        {
            var data = await db.SystemEnum.Include(a => a.SystemEnumValues_EnumId).AsNoTracking().Where(a => a.Name.Equals(enumName)).Select(a => a.SystemEnumValues_EnumId).FirstOrDefaultAsync();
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
            var data = await db.SystemModel.Include(a => a.Properties_SystemModelId.Where(a => a.SearchVisibility)).AsNoTracking().FirstOrDefaultAsync(a => a.Name.ToLower().Equals(modelName.ToLower()));

            if (data == null) return NotFound();

            var defaultColumn = data.Properties_SystemModelId.Single(a => a.Name.Equals(data.DefaultSelectedProperty));
            if(defaultColumn.RelationType.Equals(SystemModelPropertyRelationType.None) && defaultColumn.Type.Contains("|enum"))
            {
                var enumValues = await (from a in db.SystemEnum
                                        join b in db.SystemEnumValues on a.Id equals b.EnumId
                                        where a.Name.Equals(defaultColumn.Type.Replace("|enum", ""))
                                        select new EnumNameValuePairVM
                                        {
                                            Name = b.EnumValName,
                                            Value = b.EnumValValue
                                        }).ToListAsync();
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

            var data = await db.SystemLoginSlider.FromSqlRaw(AdvancedSearch.MakeQuery(request.Input, "SystemLoginSlider", db)).OrderBy(request.SortBy, request.SortType).ToListAsync();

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

            var data = await db.SystemLanguage.FromSqlRaw(AdvancedSearch.MakeQuery(request.Input, "SystemLanguage", db)).OrderBy(request.SortBy, request.SortType).ToListAsync();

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
        public async Task<IActionResult> SystemUser(PagedListRequestModel request)
        {
            request = AdvancedSearch.ProccessRequest(request, "Id", "desc");

            var data = await db.ApplicationUser.FromSqlRaw(AdvancedSearch.MakeQuery(request.Input, "SystemUser", db))
                .OrderBy(request.SortBy, request.SortType).ToPagedListAsync(request);

            ViewData["Data"] = data;

            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> EditSystemUser(InlineEditVM input)
        {
            if (string.IsNullOrEmpty(input.CacheId))
            {
                var item = await db.ApplicationUser.SingleOrDefaultAsync(a => a.Id.Equals(input.RowId));
                if (item == null)
                    return NotFound();

                if (input.Column == "Firstname")
                    item.Firstname = input.Value;
                else if (input.Column == "Lastname")
                    item.Lastname = input.Value;
                else if (input.Column == "Email")
                    item.Email = input.Value;
                else if (input.Column == "PhoneNumber")
                    item.PhoneNumber = input.Value;

                try
                {
                    await db.SaveChangesAsync();
                }
                catch (Exception e)
                {
                    return StatusCode(500, e.Message);
                }
            }
            else
            {
                var cachedData = _memoryCache.Get<List<ApplicationUser>>(input.CacheId);
                var item = cachedData.SingleOrDefault(a => a.Id.Equals(input.RowId));
                if (item == null)
                    return NotFound();

                if (input.Column == "Firstname")
                    item.Firstname = input.Value;
                else if (input.Column == "Lastname")
                    item.Lastname = input.Value;
                else if (input.Column == "Email")
                    item.Email = input.Value;
                else if (input.Column == "PhoneNumber")
                    item.PhoneNumber = input.Value;

                cachedData.Add(item);

                _memoryCache.Set(input.CacheId, cachedData);
            }
            return Json(true);
        }
        #endregion

        #region SystemTranslate
        [HttpPost]
        public async Task<IActionResult> SystemTranslate(PagedListRequestModel request)
        {
            request = AdvancedSearch.ProccessRequest(request, "Id", "desc");

            var data = await db.SystemTranslate.FromSqlRaw(AdvancedSearch.MakeQuery(request.Input, "SystemTranslate", db)).Include(a => a.SystemLanguage)
                .OrderBy(request.SortBy, request.SortType).ToPagedListAsync(request);
           
            ViewData["Data"] = data;

            return PartialView();
        }

        [HttpPost]
        public IActionResult SystemTranslateCache(PagedListRequestModel request, string cacheId)
        {
            if (string.IsNullOrEmpty(cacheId))
                return BadRequest();

            request = AdvancedSearch.ProccessRequest(request, "Id", "desc");

            var cachedData = _memoryCache.Get<FormViewModel>(cacheId);
            
            var data = cachedData.SystemTranslateList.AsQueryable().Where(AdvancedSearch.MakeWhereCondition(request.Input, "SystemTranslate", db))
                .OrderBy(request.SortBy, request.SortType).ToPagedList(request);

            ViewData["Data"] = data;

            return PartialView(nameof(SystemTranslate));
        }

        [HttpPost]
        public async Task<IActionResult> EditSystemTranslate(InlineEditVM input)
        {
            if (string.IsNullOrEmpty(input.CacheId))
            {
                var item = await db.SystemTranslate.SingleOrDefaultAsync(a => a.RowId.Equals(input.RowId));
                if (item == null)
                    return NotFound();

                if (input.Column == "Key")
                    item.Key = input.Value;
                else if (input.Column == "Value")
                    item.Value = input.Value;
                else if (input.Column == "Type")
                    item.Type = input.Value.GetEnumValue<SystemTranslateTypes>();

                try
                {
                    await db.SaveChangesAsync();
                }
                catch (Exception e)
                {
                    return StatusCode(500, e.Message);
                }
            }
            else
            {
                var cachedData = _memoryCache.Get<FormViewModel>(input.CacheId);
                var item = cachedData.SystemTranslateList.SingleOrDefault(a => a.RowId.Equals(input.RowId));
                if (item == null)
                    return NotFound();

                if (input.Column == "Key")
                    item.Key = input.Value;
                else if (input.Column == "Value")
                    item.Value = input.Value;
                else if (input.Column == "Type")
                    item.Type = input.Value.GetEnumValue<SystemTranslateTypes>();

                cachedData.SystemTranslatesChangedId.Add(item.Id);

                _memoryCache.Set(input.CacheId, cachedData);
            }
            return Json(true);
        }

        #endregion

        [HttpPost]
        public IActionResult TemplateSystemTranslateVMCache(PagedListRequestModel request, string cacheId)
        {
            if (string.IsNullOrEmpty(request.CacheId))
                return BadRequest();

            request = AdvancedSearch.ProccessRequest(request, "Id", "desc");

            var cachedData = _memoryCache.Get<ParentChildViewModel>(request.CacheId);

            var data = cachedData.SystemTranslateList.AsQueryable().Where(AdvancedSearch.MakeWhereCondition(request.Input, "SystemTranslate", db))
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

            request = AdvancedSearch.ProccessRequest(request, "Id", "desc");

            var cachedData = _memoryCache.Get<ParentChildViewModel>(request.CacheId);

            var data = cachedData.SystemHelpList.AsQueryable().Where(AdvancedSearch.MakeWhereCondition(request.Input, "SystemHelp", db))
                .OrderBy(request.SortBy, request.SortType).ToPagedList(request);

            ViewData["Data"] = data;
            ViewData["CacheId"] = cacheId;

            return PartialView();
        }
    }
}
