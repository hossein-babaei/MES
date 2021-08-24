using Helpers.Controller;
using MES.Infra.Data.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
            var data = await db.SystemLoginSlider.FromSqlRaw(AdvancedSearch.MakeQuery("select * from SystemLoginSlider with(nolock) where ", input)).OrderByDescending(a => a.Id).ToListAsync();

            return PartialView(data);
        }

        [HttpPost]
        public async Task<IActionResult> SystemLanguage(string[] input)
        {
            var data = await db.SystemLanguage.FromSqlRaw(AdvancedSearch.MakeQuery("select * from SystemLanguage with(nolock) where ", input)).OrderByDescending(a => a.Id).ToListAsync();

            return PartialView(data);
        }
    }
}
