using Helpers.Controller;
using MES.Domain.Enums;
using MES.Extenstions;
using MES.Infra.Data.Context;
using MES.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Controllers
{
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext db;

        public SearchController(ApplicationDbContext context)
        {
            db = context;
        }

        [HttpPost("/get-enum-values")]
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
            var data = await db.SystemModel.Include(a => a.Properties_SystemModelId).AsNoTracking().FirstOrDefaultAsync(a => a.Name.ToLower().Equals(modelName.ToLower()));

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
        public async Task<IActionResult> SystemLoginSlider(SearchDataRequest request)
        {
            request.SortBy = string.IsNullOrWhiteSpace(request.SortBy) ? "Id" : request.SortBy;
            request.SortType = string.IsNullOrWhiteSpace(request.SortType) ? "desc" : request.SortType;

            var data = await db.SystemLoginSlider.FromSqlRaw(AdvancedSearch.MakeQuery(request.Input, "SystemLoginSlider", db)).OrderBy(request.SortBy, request.SortType).ToListAsync();

            ViewData["Response"] = new SearchDataResponse()
            {
                Input = string.Join(";;;", request.Input),
                SortBy = request.SortBy,
                SortType = request.SortType
            };

            return PartialView(data);
        }

        [HttpPost]
        public async Task<IActionResult> SystemLanguage(SearchDataRequest request)
        {
            request.SortBy = string.IsNullOrWhiteSpace(request.SortBy) ? "Id" : request.SortBy;
            request.SortType = string.IsNullOrWhiteSpace(request.SortType) ? "desc" : request.SortType;

            var data = await db.SystemLanguage.FromSqlRaw(AdvancedSearch.MakeQuery(request.Input, "SystemLanguage", db)).OrderBy(request.SortBy, request.SortType).ToListAsync();

            ViewData["Response"] = new SearchDataResponse()
            {
                Input = string.Join(";;;", request.Input),
                SortBy = request.SortBy,
                SortType = request.SortType
            };

            return PartialView(data);
        }

        [HttpPost]
        public async Task<IActionResult> SystemTranslate(PagedListRequest request)
        {
            int pageNum = request.PageNumber ?? 1;
            int pageSize = request.PageSize ?? 15;
            request.SortBy = string.IsNullOrWhiteSpace(request.SortBy) || request.SortBy.Equals("reset") ? "Id" : request.SortBy;
            request.SortType = string.IsNullOrWhiteSpace(request.SortType) || request.SortBy.Equals("Id") ? "desc" : request.SortType;

            var data = await db.SystemTranslate.FromSqlRaw(AdvancedSearch.MakeQuery(request.Input, "SystemTranslate", db)).Include(a => a.SystemLanguage)
                .OrderBy(request.SortBy, request.SortType).ToPagedListAsync(request);
           
            ViewData["Data"] = data;
            ViewData["Response"] = new SearchDataResponse()
            {
                Input = request.Input != null ? string.Join(";;;", request.Input) : null,
                SortBy = request.SortBy,
                SortType = request.SortType.Equals("desc") ? "asc" : "desc"
            };

            return PartialView();
        }
    }
}
