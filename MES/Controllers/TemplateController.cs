using Helpers;
using Helpers.Controller;
using MES.Domain.Enums;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using MES.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Mvc.Controllers
{
    public class TemplateController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IMemoryCache _memoryCache;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<MessageResource> _localizer;
        private readonly MemoryCacheEntryOptions options = new() { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(20) };

        public TemplateController(ApplicationDbContext context, IMemoryCache memoryCache, UserManager<ApplicationUser> userManager, IStringLocalizer<MessageResource> localizer)
        {
            db = context;
            _memoryCache = memoryCache;
            _userManager = userManager;
            _localizer = localizer;
        }

        public IActionResult List(int? p, int? size)
        {
            var pageNumber = p ?? 1;
            var pageSize = size ?? 15;

            ViewData["Data"] = db.SystemLanguage.AsNoTracking().OrderBy(a => a.Id).ToPagedList(pageNumber, pageSize);
            return View();
        }

        [HttpGet("{controller}/{action}/{rowId}")]
        public async Task<IActionResult> EditForm(string rowId)
        {
            if (string.IsNullOrWhiteSpace(rowId))
                return BadRequest();

            var item = await db.SystemLanguage.FirstOrDefaultAsync(a => a.RowId.Equals(rowId));

            if (item == null)
                return NotFound();

            //checking cached data existance
            string cacheId = rowId + "-edit-form";
            if (_memoryCache.TryGetValue(cacheId, out FormViewModel cachedData))
            {
                ViewData["ViewModel"] = cachedData;
                return View(cachedData.SystemLanguage);
            }

            GetCultures cultures = new();

            var model = new FormViewModel
            {
                CacheId = cacheId,
                Cultures = cultures.GetAll().OrderBy(a => a.Name).ToList(),
                SystemLanguage = item,
                SystemTranslatesChangedId = new List<long>(),
                SystemTranslateList = await db.SystemTranslate.Include(a => a.SystemLanguage).ToListAsync()
            };

            model.SystemTranslates = model.SystemTranslateList.Where(a => a.LanguageId.Equals(item.Id)).OrderByDescending(a => a.Id).ToPagedList(1, 15);
            model.SystemTranslates.SearchDataResponse = new SearchDataResponseModel
            {
                SortBy = "Id",
                SortType = "desc",
                Input = AdvancedSearch.MakeSearchString(AdvancedSearchGlue.Initial, "readonly", "SystemLanguage", SystemModelPropertyRelationType.One, "SystemLanguage", true, "eq", "1"),
                TargetControllerForEditUrl = "Template"
            };

            ViewData["ViewModel"] = model;

            _memoryCache.Set(model.CacheId, model, options);

            return View(model.SystemLanguage);
        }

        [HttpPost]
        public async Task<IActionResult> EditForm(SystemLanguage input, string CacheId)
        {
            if (!ModelState.IsValid)
                return BadRequest(_localizer["The operation was not successful. Details: Form validation error, please review posted data."].ToString());

            var item = await db.SystemLanguage.FindAsync(input.Id);
            item.Name = input.Name;
            item.NativeName = input.NativeName;
            item.RegionShortName = input.RegionShortName;
            item.IsActive = input.IsActive;

            if (_memoryCache.TryGetValue(CacheId, out FormViewModel cachedData))
            {
                if (cachedData.SystemTranslatesChangedId.Any())
                {
                    var cachedSystemTranslates = cachedData.SystemTranslateList;
                    var data = await db.SystemTranslate.Where(a => cachedData.SystemTranslatesChangedId.Distinct().Contains(a.Id)).ToListAsync();
                    foreach (var systemTranslate in data)
                    {
                        var cachedSystemTranslate = cachedSystemTranslates.Single(a => a.Id.Equals(systemTranslate.Id));
                        systemTranslate.Key = cachedSystemTranslate.Key;
                        systemTranslate.Value = cachedSystemTranslate.Value;
                        systemTranslate.LastModifiedDateTime = DateTime.Now;
                    }
                }
            }

            //try
            //{
            //    await db.SaveChangesAsync();
            //}
            //catch (Exception e)
            //{
            //    return StatusCode(500, e.Message);
            //}

            return Ok(_localizer["The operation was successful."].ToString());
        }

        [HttpGet]
        public IActionResult CreateSystemTranslate(long id)
        {
            ViewData["LanguageId"] = id;
            return PartialView("~/Views/Template/Create/SystemTranslate.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateSystemTranslate(SystemTranslate s)
        {
            if (!ModelState.IsValid)
                return BadRequest(_localizer["The operation was not successful. Details: Form validation error, please review posted data."].ToString());

            db.Add(s);

            //try
            //{
            //    await db.SaveChangesAsync();
            //}
            //catch (Exception e)
            //{
            //    return StatusCode(500, e.Message);
            //}

            return Ok(_localizer["The operation was successful."].ToString());
        }

        [HttpGet]
        public IActionResult EditSystemTranslate(string id, string cacheId)
        {
            ViewData["CacheId"] = cacheId;
            var cachedData = _memoryCache.Get<FormViewModel>(cacheId);

            return PartialView("~/Views/Template/Edit/SystemTranslate.cshtml", cachedData.SystemTranslateList.FirstOrDefault(a => a.RowId.Equals(id)));
        }

        [HttpPost]
        public IActionResult EditSystemTranslate(SystemTranslate s, string CacheId)
        {
            if (!ModelState.IsValid)
                return BadRequest(_localizer["The operation was not successful. Details: Form validation error, please review posted data."].ToString());

            var cachedData = _memoryCache.Get<FormViewModel>(CacheId);

            var item = cachedData.SystemTranslateList.Single(a => a.Id.Equals(s.Id));

            item.Key = s.Key;
            item.LastModifiedDateTime = DateTime.Now;
            item.Type = s.Type;
            item.Value = s.Value;

            cachedData.SystemTranslatesChangedId.Add(item.Id);

            _memoryCache.Set(CacheId, cachedData);

            return Json(new { message = _localizer["The operation was successful."].ToString(), status = "success" });
        }

        public IActionResult DiscardEditForm(string id)
        {
            if (_memoryCache.TryGetValue(id, out object cache))
                _memoryCache.Remove(id);

            return RedirectToAction(nameof(List));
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
        public List<long> SystemTranslatesChangedId { get; set; }
        public List<SystemTranslate> SystemTranslateList { get; set; }
        public IPagedList<SystemTranslate> SystemTranslates { get; set; }
    }

    public class ParentChildViewModel
    {
        public string CacheId { get; set; }
        public List<CultureModel> Cultures { get; set; }
        public SystemLanguage SystemLanguage { get; set; }
        public List<TemplateSystemTranslateVM> SystemTranslateList { get; set; }
        public IPagedList<TemplateSystemTranslateVM> SystemTranslates { get; set; }
    }

    public class TemplateSystemTranslateVM
    {
        public long Id { get; set; }
        public string Key { get; set; }

        [Display(Name = "TemplateSystemTranslateVM**Value")]
        public string Value { get; set; }

        [Display(Name = "TemplateSystemTranslateVM**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [EnumDataType(typeof(SystemTranslateTypes))]
        public SystemTranslateTypes Type { get; set; } = SystemTranslateTypes.ViewsAndContents;

        [Display(Name = "TemplateSystemTranslateVM**Language")]
        [ForeignKey(nameof(SystemLanguage))]
        public long? LanguageId { get; set; }
        public ICollection<SystemHelp> SystemHelps_SystemTranslateId { get; set; }
        public string RowId { get; set; }

    }
}
