using Helpers;
using Helpers.Controller;
using MES.Domain.Enums;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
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
        private readonly UserManager<ApplicationUser> _userManager;

        public TemplateController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            db = context;
            _userManager = userManager;
        }

        public IActionResult List()
        {
            ViewData["Data"] = db.SystemLanguage.AsNoTracking().OrderBy(a => a.Id).ToPagedList(1, 15);
            return View();
        }

        public async Task<IActionResult> EditForm()
        {
            string userId = _userManager.GetUserId(User);
            GetCultures cultures = new();

            var model = new FormViewModel
            {
                CacheId = userId + "edit-form",
                Cultures = cultures.GetAll().OrderBy(a => a.Name).ToList(),
                SystemLanguage = await db.SystemLanguage.FindAsync(1L),
                SystemTranslates = await db.SystemTranslate.Include(a => a.SystemLanguage).AsNoTracking().Where(a => a.LanguageId.Equals(1L)).OrderByDescending(a => a.Id).ToPagedListAsync(1, 15)
            };

            model.SystemTranslates.SearchDataResponse = new SearchDataResponseModel
            {
                SortBy = "Id",
                SortType = "desc",
                Input = AdvancedSearch.MakeSearchString(AdvancedSearchGlue.Initial, "SystemLanguage", SystemModelPropertyRelationType.One, "SystemLanguage", true, "eq", "1")
            };

            ViewData["ViewModel"] = model;
            
            var x = JsonConvert.SerializeObject(model);

            HttpContext.Session.GetString(model.CacheId);
            HttpContext.Session.SetString(model.CacheId, x);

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
        public List<CultureModel> Cultures { get; set; }
        public SystemLanguage SystemLanguage { get; set; }
        public IPagedList<SystemTranslate> SystemTranslates { get; set; }
    }
}
