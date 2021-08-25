using Helpers.Controller;
using MES.Infra.Data.Context;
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
        public async Task<IActionResult> SystemLoginSlider(string[] input)
        {
            var data = await db.SystemLoginSlider.FromSqlRaw(AdvancedSearch.MakeQuery(db, "select * from SystemLoginSlider with(nolock) where ", input, "SystemLoginSlider")).OrderByDescending(a => a.Id).ToListAsync();

            return PartialView(data);
        }

        [HttpPost]
        public async Task<IActionResult> SystemLanguage(string[] input)
        {
            var data = await db.SystemLanguage.FromSqlRaw(AdvancedSearch.MakeQuery(db, "select * from SystemLanguage with(nolock) where ", input, "SystemLanguage")).OrderByDescending(a => a.Id).ToListAsync();

            return PartialView(data);
        }

        [HttpPost]
        public async Task<IActionResult> SystemTranslate(string[] input, int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? 15;

            var data = await db.SystemTranslate.FromSqlRaw(AdvancedSearch.MakeQuery(db, "select * from SystemTranslate with(nolock) where ", input, "SystemTranslate"))
                .Include(a => a.SystemLanguage).OrderByDescending(a => a.Id).ToPagedListAsync(pageNum, pageSize);

            ViewData["Data"] = data;
            ViewData["Input"] = input;

            return PartialView(data);
        }
    }
}
