using Helpers.Controller;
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

        [HttpPost]
        public async Task<IActionResult> SystemLoginSlider(SearchDataRequest request)
        {
            request.SortBy = string.IsNullOrWhiteSpace(request.SortBy) ? "Id" : request.SortBy;
            request.SortType = string.IsNullOrWhiteSpace(request.SortType) ? "desc" : request.SortType;

            var data = await db.SystemLoginSlider.FromSqlRaw(AdvancedSearch.MakeQuery(request.Input, "SystemLoginSlider", request.SortBy, request.SortType)).ToListAsync();

            ViewData["Response"] = new SearchDataResponse()
            {
                Input = request.Input,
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

            var data = await db.SystemLanguage.FromSqlRaw(AdvancedSearch.MakeQuery(request.Input, "SystemLanguage", request.SortBy, request.SortType)).ToListAsync();

            ViewData["Response"] = new SearchDataResponse()
            {
                Input = request.Input,
                SortBy = request.SortBy,
                SortType = request.SortType
            };

            return PartialView(data);
        }

        [HttpPost]
        public async Task<IActionResult> SystemTranslate(SearchDataRequest request)
        {
            int pageNum = request.PageNumber ?? 1;
            int pageSize = request.PageSize ?? 15;
            request.SortBy = string.IsNullOrWhiteSpace(request.SortBy) ? "Id" : request.SortBy;
            request.SortType = string.IsNullOrWhiteSpace(request.SortType) ? "desc" : request.SortType;

            var data = await db.SystemTranslate.FromSqlRaw(AdvancedSearch.MakeQuery(request.Input, "SystemTranslate", request.SortBy, request.SortType))
                .Include(a => a.SystemLanguage).ToPagedListAsync(pageNum, pageSize);

            ViewData["Data"] = data;
            ViewData["Response"] = new SearchDataResponse()
            {
                Input = request.Input,
                SortBy = request.SortBy,
                SortType = request.SortType
            };

            return PartialView();
        }
    }
}
