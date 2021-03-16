using Helpers;
using MES.Data;
using MES.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Controllers
{
    public class SettingsController : Controller
    {
        private readonly ReadTranslates _rt;
        private readonly ApplicationDbContext db;
        private readonly IWebHostEnvironment _environment;
        private readonly GenerateViewNotification _notification;
        private readonly IStringLocalizer<MessageResource> _localizer;

        public SettingsController(
            ReadTranslates rt, 
            ApplicationDbContext context, 
            IWebHostEnvironment environment, 
            GenerateViewNotification notification,
            IStringLocalizer<MessageResource> localizer)
        {
            _rt = rt;
            db = context;
            _environment = environment;
            _notification = notification;
            _localizer = localizer;
        }

        #region SystemLanguage
        [HttpGet]
        public async Task<IActionResult> SystemLanguage()
        {
            await _rt.ReadAsync();
            return View(await db.SystemLanguage.OrderBy(a => a.Id).ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> CreateSystemLanguage()
        {
            var currentLanguages = await db.SystemLanguage.AsNoTracking().Select(a => a.Name).ToListAsync();

            GetCultures cultures = new GetCultures();
            var cultureList = cultures.GetAll().Where(a => !currentLanguages.Contains(a.Name)).OrderBy(a => a.Name).ToList();

            var firstItem = cultureList.First();
            var model = new SystemLanguage
            {
                DisplayName = firstItem.DisplayName,
                IsActive = true,
                LanguageShortName = firstItem.TwoLetterISOLanguageName,
                Name = firstItem.Name,
                NativeName = firstItem.NativeName,
                RegionShortName = firstItem.TwoLetterISORegionName
            };

            ViewData["CultureList"] = cultureList;

            return PartialView("~/Views/Settings/Create/SystemLanguage.cshtml", model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSystemLanguage(SystemLanguage s)
        {
            if (ModelState.IsValid)
            {
                db.Add(s);
                try
                {
                    await db.SaveChangesAsync();
                    TempData.Put("Notification", _notification.GlobalSuccess());
                }
                catch (Exception e)
                {
                    TempData.Put("Notification", _notification.GlobalException(e));
                }
            }
            else
                TempData.Put("Notification", _notification.GlobalFormInvalid());

            return RedirectToAction("SystemLanguage");
        }

        [HttpGet]
        public async Task<IActionResult> EditSystemLanguage(long id)
        {
            var currentLanguages = await db.SystemLanguage.AsNoTracking().Where(a => !a.Id.Equals(id)).Select(a => a.Name).ToListAsync();

            GetCultures cultures = new GetCultures();
            ViewData["CultureList"] = cultures.GetAll().Where(a => !currentLanguages.Contains(a.Name)).OrderBy(a => a.Name).ToList();

            return PartialView("~/Views/Settings/Edit/SystemLanguage.cshtml", await db.SystemLanguage.FindAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> EditSystemLanguage(SystemLanguage s)
        {
            if (ModelState.IsValid)
            {
                var item = await db.SystemLanguage.FindAsync(s.Id);
                item.IsActive = s.IsActive;
                item.DisplayName = s.DisplayName;
                item.LanguageShortName = s.LanguageShortName;
                item.Name = s.Name;
                item.NativeName = s.NativeName;
                item.RegionShortName = s.RegionShortName;

                db.Update(item);
                try
                {
                    await db.SaveChangesAsync();
                    TempData.Put("Notification", _notification.GlobalSuccess());
                }
                catch (Exception e)
                {
                    TempData.Put("Notification", _notification.GlobalException(e));
                }
            }
            else
                TempData.Put("Notification", _notification.GlobalFormInvalid());

            return RedirectToAction("SystemLanguage");
        }
        #endregion

        #region SystemTranslate

        #endregion
    }
}
