using Helpers;
using MES.Domain.Enums;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Mvc.Controllers
{
    public class TemplateController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IMemoryCache _memoryCache;
        private readonly MemoryCacheEntryOptions options = new() { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(30) };

        public TemplateController(ApplicationDbContext context, IMemoryCache memoryCache)
        {
            db = context;
            _memoryCache = memoryCache;
        }

        public IActionResult List()
        {
            ViewData["Data"] = db.SystemLanguage.AsNoTracking().OrderBy(a => a.Id).ToPagedList(1, 15);
            return View();
        }

        public async Task<IActionResult> EditForm()
        {
            GetCultures cultures = new();
            ViewData["CultureList"] = cultures.GetAll().OrderBy(a => a.Name).ToList();

            var model = new FormViewModel
            {
                CacheId = Guid.NewGuid().ToString(),
                SystemLanguage = await db.SystemLanguage.FindAsync(1L),
                SystemTranslates = await db.SystemTranslate.Include(a => a.SystemLanguage).AsNoTracking().Where(a => a.LanguageId.Equals(1L)).OrderByDescending(a => a.Id).ToPagedListAsync(1, 15)
            };

            ViewData["ViewModel"] = model;
            _memoryCache.Set(model.CacheId, model, options);

            return View(model.SystemLanguage);
        }

        public IActionResult TabbedForm()
        {
            GetCultures cultures = new();
            ViewData["CultureList"] = cultures.GetAll().OrderBy(a => a.Name).ToList();

            return View(db.SystemLanguage.Find(1L));
        }

        
    }

    public class FormViewModel
    {
        public string CacheId { get; set; }
        public SystemLanguage SystemLanguage { get; set; }
        public IPagedList<SystemTranslate> SystemTranslates { get; set; }
    }
}
