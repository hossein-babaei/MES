using Helpers;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using ResourceGenerator.Resx;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using X.PagedList;
using MES.Application.Library.Enums;
using MES.Application.Library.Attributes;
using MES.Application.Interfaces.Workflow;
using MES.Application.Interfaces.System;
using MES.Domain.Base.Interfaces;
using MES.Application.Library.StaticContents;
using MES.Application.Web.Helpers;
using MES.Application.Web.Interfaces;
using MES.Application.Web.Extensions;

namespace MES.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class SettingsController : Controller
    {
        private readonly IReadTranslates _rt;
        private readonly ApplicationDbContext db;
        private readonly IWebHostEnvironment _environment;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISystemLanguageService _systemLanguageService;
        private readonly ISystemRouteService _routeService;
        private readonly IWorkflowInfoService _workflowInfoService;
        private readonly IWorkflowStepService _workflowStepService;
        private readonly IStringLocalizer<MessageResource> _localizer;
        private readonly string culture = CultureInfo.CurrentCulture.Name;
        private readonly IMemoryCache _memoryCache;


        public SettingsController(
            IReadTranslates rt,
            ApplicationDbContext context,
            IWebHostEnvironment environment,
            GenerateViewNotification notification,
            UserManager<ApplicationUser> userManager,
            IUnitOfWork unitOfWork,
            ISystemLanguageService systemLanguageService,
            ISystemRouteService routeService,
            IWorkflowInfoService workflowInfoService,
            IWorkflowStepService workflowStepService,
            IStringLocalizer<MessageResource> localizer,
            IMemoryCache memoryCache)
        {
            _rt = rt;
            db = context;
            _environment = environment;
            _notification = notification;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _systemLanguageService = systemLanguageService;
            _routeService = routeService;
            _workflowInfoService = workflowInfoService;
            _workflowStepService = workflowStepService;
            _localizer = localizer;
            _memoryCache = memoryCache;
        }

        [HttpPost]
        public IActionResult GetSearchForm(string action)
        {
            SystemSearchModel model = new();

            switch (action)
            {
                case "SystemLanguage":
                    model.FormItems = new List<SystemSearchFormModel>
                    {
                        new SystemSearchFormModel
                        {
                            InputId = "s-LanguageName",
                            InputName = "LanguageName",
                            FieldLabel = "Language Name",
                            InputContainerClass = "form-group col-12 col-md-6",
                            InputType = StandardSearchFormInputType.text,
                            IsRequired = true
                        },
                        new SystemSearchFormModel
                        {
                            InputId = "s-LanguageShortName",
                            InputName = "LanguageShortName",
                            FieldLabel = "Language Short Name",
                            InputContainerClass = "form-group col-12 col-md-6",
                            InputType = StandardSearchFormInputType.select,
                            DefaultValue = "en,fa",
                            IsRequired = true
                        }
                    };
                    break;
                default:
                    break;
            }
            return PartialView("_StandardSearch", model);
        }

        /// <summary>
        /// Changing culture cookie
        /// </summary>
        /// 
        /// <remarks>
        /// Used to change and store user preffered language to application cookie
        /// </remarks>
        [AllowAnonymous]
        public async Task<IActionResult> ChangeLanguage(string culture)
        {
            if (string.IsNullOrWhiteSpace(culture))
            {
                return BadRequest();
            }

            if (await db.SystemLanguage.AnyAsync(a => a.Name.Equals(culture)))
            {
                Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName,
                    CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                    new CookieOptions() { Expires = DateTimeOffset.UtcNow.AddYears(1), SameSite = SameSiteMode.Strict });
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        #region SystemLanguage
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Language List")]
        [ActionFunction("System Language")]
        public async Task<IActionResult> SystemLanguage()
        {
            return View(await db.SystemLanguage.OrderBy(a => a.Id).ToListAsync());
        }

        [HttpGet]
        [Display(Name = "Create System Language")]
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
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create System Language")]
        [ActionFunction("System Language")]
        public async Task<IActionResult> CreateSystemLanguage(SystemLanguage s)
        {
            if (ModelState.IsValid)
            {
                db.Add(s);
                try
                {
                    await db.SaveChangesAsync();

                    var enLanguageId = await db.SystemLanguage.AsNoTracking().Where(a => a.Name.Equals("en-US")).Select(a => a.Id).SingleAsync();
                    var enTranslateList = await db.SystemTranslate.AsNoTracking().Where(a => a.LanguageId.Equals(enLanguageId)).ToListAsync();

                    List<SystemTranslate> listToAdd = new();

                    foreach (var t in enTranslateList)
                    {
                        listToAdd.Add(new SystemTranslate
                        {
                            Key = t.Key,
                            LanguageId = s.Id,
                            SystemType = t.SystemType,
                            Type = t.Type,
                            Value = t.Value
                        });
                    }

                    db.AddRange(listToAdd.AsEnumerable());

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
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit System Language")]
        [ActionFunction("System Language")]
        public async Task<IActionResult> EditSystemLanguage(string id)
        {
            var currentLanguages = await db.SystemLanguage.AsNoTracking().Where(a => !a.RowId.Equals(id)).Select(a => a.Name).ToListAsync();

            GetCultures cultures = new();
            ViewData["CultureList"] = cultures.GetAll().Where(a => !currentLanguages.Contains(a.Name)).OrderBy(a => a.Name).ToList();

            return PartialView("~/Views/Settings/Edit/SystemLanguage.cshtml", await db.SystemLanguage.AsNoTracking().FirstOrDefaultAsync(a => a.RowId.Equals(id)));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Language")]
        [ActionFunction("System Language")]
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
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Translate List")]
        [ActionFunction("System Translate")]
        public async Task<IActionResult> SystemTranslate(int? p, int? size, bool clearSearch = false)
        {
           
            ViewData["Languages"] = await db.SystemLanguage.AsNoTracking().Where(a => a.IsActive).ToListAsync();
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            if (clearSearch)
                _memoryCache.Remove("TranslateSearchQuery");

            var searchQuery = _memoryCache.Get("TranslateSearchQuery");

            if (searchQuery != null)
                ViewData["Data"] = await db.SystemTranslate.FromSqlRaw(searchQuery.ToString()).Include(a => a.SystemLanguage).OrderByDescending(a => a.Id).ToPagedListAsync(pageNum, pageSize);
            else
                ViewData["Data"] = await db.SystemTranslate.Include(a => a.SystemLanguage).OrderByDescending(a => a.Id).ToPagedListAsync(pageNum, pageSize);
            return View();
        }

        [HttpGet]
        [Display(Name = "Create System Translate")]
        public async Task<IActionResult> CreateSystemTranslate()
        {
            ViewData["Languages"] = await db.SystemLanguage.AsNoTracking().Where(a => a.IsActive).ToListAsync();
            return PartialView("~/Views/Settings/Create/SystemTranslate.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create System Translate")]
        [ActionFunction("System Translate")]
        public async Task<IActionResult> CreateSystemTranslate(SystemTranslate t)
        {
            if (ModelState.IsValid)
            {
                // checking duplicate
                if (await db.SystemTranslate.AnyAsync(a => a.Key.Equals(t.Key) && a.Type.Equals(t.Type) && a.LanguageId.Equals(t.LanguageId)))
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["This translation has already been inserted."].ToString()));
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                t.SystemType = (SystemTranslateSystemTypes)t.Type;
                db.Add(t);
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

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit System Translate")]
        [ActionFunction("System Translate")]
        public async Task<IActionResult> EditSystemTranslate(string id)
        {
            ViewData["Languages"] = await db.SystemLanguage.AsNoTracking().Where(a => a.IsActive).ToListAsync();
            return PartialView("~/Views/Settings/Edit/SystemTranslate.cshtml", await db.SystemTranslate.AsNoTracking().FirstAsync(a => a.RowId.Equals(id)));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Translate")]
        [ActionFunction("System Translate")]
        public async Task<IActionResult> EditSystemTranslate(SystemTranslate t)
        {
            if (ModelState.IsValid)
            {
                // checking duplicate
                if (!await db.SystemTranslate.AnyAsync(a => a.Key.Equals(t.Key) && a.LanguageId.Equals(t.LanguageId) && a.Type.Equals(t.Type) && !a.Id.Equals(t.Id)))
                {
                    var i = await db.SystemTranslate.FindAsync(t.Id);
                    i.LanguageId = t.LanguageId;
                    i.Key = t.Key;
                    i.Value = t.Value;
                    i.Type = t.Type;
                    db.Update(i);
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
                    TempData.Put("Notification", _notification.CustomError(_localizer["This translation has already been inserted."].ToString()));
            }
            else
                TempData.Put("Notification", _notification.GlobalFormInvalid());

            return Redirect(Request.Headers["Referer"].ToString());
        }


        /// <summary>
        /// The task of this method is to read the keys inserted in the program and save them in the database.
        /// </summary>
        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Update System Translate Keys ")]
        [ActionFunction("System Translate")]
        public async Task<IActionResult> UpdateSystemTranslateKeys()
        {
            await _rt.ReadAsync();
            TempData.Put("Notification", _notification.GlobalSuccess());
            return RedirectToAction(nameof(SystemTranslate));
        }

        /// <summary>
        /// Generating .resx files from db
        /// </summary>
        /// <param name="languageId">0 for all</param>
        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Update Language Resource Files")]
        [ActionFunction("System Translate")]
        public async Task<IActionResult> UpdateResources(int languageId)
        {
            //getting system translate as list
            var query = db.SystemTranslate.Where(a => !string.IsNullOrWhiteSpace(a.Value)).AsQueryable();

            if (languageId != 0)
                query = query.Where(a => a.LanguageId.Equals(languageId));

            var data = await query.AsNoTracking().ToListAsync();

            //getting system languages as list
            var languages = new List<SystemLanguage>();
            if (languageId != 0)
                languages.Add(await db.SystemLanguage.FindAsync(languageId));
            else
                languages.AddRange(await db.SystemLanguage.AsNoTracking().ToListAsync());

            var controllerMessages = data.Where(a => a.Type.Equals((byte)SystemTranslateTypes.ControllerMessages)).ToList();
            var dataAnnotations = data.Where(a => a.Type.Equals((byte)SystemTranslateTypes.DataAnnotations)).ToList();
            var viewsAndContents = data.Where(a => a.Type.Equals((byte)SystemTranslateTypes.ViewsAndContents) || a.Type.Equals((byte)SystemTranslateTypes.NavigationMap) || a.Type.Equals((byte)SystemTranslateTypes.Function)).ToList();
            var pageTitles = data.Where(a => a.Type.Equals((byte)SystemTranslateTypes.PageTitle)).ToList();

            foreach (var lang in languages)
            {
                data = pageTitles.Where(a => a.LanguageId.Equals(lang.Id)).ToList();
                if (data.Any())
                {
                    var ControllerMessagesResourceManager = new ResxWriter(Path.Combine(_environment.ContentRootPath, "Resources", "Models", $"PageTitleResource.{lang.Name.ToLower()}.resx"));
                    var ControllerMessagesResourceDataList = new List<ResxElement>();

                    foreach (var item in data)
                    {
                        ControllerMessagesResourceDataList.Add(new ResxElement
                        {
                            Key = item.Key,
                            Value = item.Value,
                            Comment = $"Type = {item.Type}"
                        });
                    }
                    _ = await ControllerMessagesResourceManager.AddRangeAsync(ControllerMessagesResourceDataList, true);
                    _ = await ControllerMessagesResourceManager.SaveAsync();
                }

                data = controllerMessages.Where(a => a.LanguageId.Equals(lang.Id)).ToList();
                if (data.Any())
                {
                    var ControllerMessagesResourceManager = new ResxWriter(Path.Combine(_environment.ContentRootPath, "Resources", "Models", $"MessageResource.{lang.Name.ToLower()}.resx"));
                    var ControllerMessagesResourceDataList = new List<ResxElement>();

                    foreach (var item in data)
                    {
                        ControllerMessagesResourceDataList.Add(new ResxElement
                        {
                            Key = item.Key,
                            Value = item.Value,
                            Comment = $"Type = {item.Type}"
                        });
                    }
                    _ = await ControllerMessagesResourceManager.AddRangeAsync(ControllerMessagesResourceDataList, true);
                    _ = await ControllerMessagesResourceManager.SaveAsync();
                }


                data = dataAnnotations.Where(a => a.LanguageId.Equals(lang.Id)).ToList();
                if (data.Any())
                {
                    var DataAnnotationsResourceManager = new ResxWriter(Path.Combine(_environment.ContentRootPath, "Resources", "Models", $"DataAnnotationResource.{lang.Name.ToLower()}.resx"));
                    var DataAnnotationsResourceDataList = new List<ResxElement>();
                    foreach (var item in data)
                    {
                        DataAnnotationsResourceDataList.Add(new ResxElement
                        {
                            Key = item.Key,
                            Value = item.Value,
                            Comment = $"Type = {item.Type}"
                        });
                    }
                    _ = await DataAnnotationsResourceManager.AddRangeAsync(DataAnnotationsResourceDataList, true);
                    _ = await DataAnnotationsResourceManager.SaveAsync();
                }


                data = viewsAndContents.Where(a => a.LanguageId.Equals(lang.Id)).ToList();
                if (data.Any())
                {
                    var ViewsAndContentsResourceManager = new ResxWriter(Path.Combine(_environment.ContentRootPath, "Resources", "Models", $"ViewResource.{lang.Name.ToLower()}.resx"));
                    var ViewsAndContentsResourceDataList = new List<ResxElement>();
                    foreach (var item in data)
                    {
                        ViewsAndContentsResourceDataList.Add(new ResxElement
                        {
                            Key = item.Key,
                            Value = item.Value,
                            Comment = $"Type = {item.Type}"
                        });
                    }
                    _ = await ViewsAndContentsResourceManager.AddRangeAsync(ViewsAndContentsResourceDataList, true);
                    _ = await ViewsAndContentsResourceManager.SaveAsync();
                }
            }

            TempData["msg"] = _localizer["Opration was successful. |success"].ToString();
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Get Group Annotation Translate (Ajax)")]
        [ActionFunction("System Translate")]
        public async Task<IActionResult> GetGroupAnnotationTranslate(string keyword, int languageId)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(_localizer["Keyword is null."].ToString());

            var data = await db.SystemTranslate.Include(a => a.SystemLanguage)
                .Where(a => a.Key.Contains("**") && a.SystemType.Value.Equals(SystemTranslateSystemTypes.AnnotationDisplayName) && a.LanguageId.Value.Equals(languageId))
                .Select(a => new GroupAnnotationTranslateVM
                {
                    Id = a.Id,
                    Key = a.Key,
                    Value = string.IsNullOrEmpty(a.Value) ? "---" : a.Value,
                    Language = $"{a.SystemLanguage.Name}"
                })
                .ToListAsync();

            foreach (var item in data.AsParallel())
            {
                var arr = item.Key.Split("**");
                item.Model = arr[0];
                item.Key = arr[1];
            }

            data = data.Where(a => a.Key.ToLowerInvariant().Equals(keyword.ToLowerInvariant())).ToList();

            //return Json(new { data, languageId, keyword });
            return Json(data);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Group Annotation Translate")]
        [ActionFunction("System Translate")]
        public async Task<IActionResult> SaveGroupAnnotationTranslate(string idList, string newTranslate)
        {
            var arr = idList.Split(',');
            List<long> ids = new();
            foreach (var item in arr)
            {
                ids.Add(Convert.ToInt64(item));
            }

            var data = await db.SystemTranslate.Where(a => ids.Contains(a.Id)).ToListAsync();
            foreach (var item in data)
            {
                item.Value = newTranslate;
            }

            db.UpdateRange(data.AsEnumerable());

            try
            {
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }

        /// <summary>
        /// Advanced search in system translates. this action called from ajax request in system-translate.js (submitSearch)
        /// </summary>
        /// <param name="input">User input commands</param>
        /// <param name="languageId">LanguageId column on SystemTranslate table</param>
        /// <param name="translateType">Type column on SystemTranslate table</param>
        /// <param name="p">Page number</param>
        /// <param name="size">Page size</param>
        /// <returns>partial view of result</returns>
        [HttpPost]
        [Display(Name = "Search Translate")]
        public async Task<IActionResult> SearchTranslate(string[] input, long languageId, byte translateType, int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            string query = "select * from SystemTranslate with(nolock) where ";

            foreach (var item in input)
            {
                string decodedItem = HttpUtility.UrlDecode(item);
                var itemArray = decodedItem.Split('&');

                string glue = itemArray[0].Split('=')[1];
                string tableColumn = itemArray[1].Split('=')[1];
                int status = Convert.ToInt32(itemArray[2].Split('=')[1]);
                string type = itemArray[3].Split('=')[1];
                string keyword = itemArray[4].Split('=')[1];

                if (!item.Equals(input[0]))
                    query += $" {glue} ";

                if (status == 0)
                {
                    query += type switch
                    {
                        "%a%" => $"{tableColumn} not like N'%{keyword}%'",
                        "a%" => $"{tableColumn} not like N'{keyword}%'",
                        "%a" => $"{tableColumn} not like N'%{keyword}'",
                        "=" => $"{tableColumn}!='{keyword}'",
                        ">" => $"not {tableColumn}>'{keyword}'",
                        "<" => $"not {tableColumn}<'{keyword}'",
                        ">=" => $"not {tableColumn}>='{keyword}'",
                        "<=" => $"not {tableColumn}<='{keyword}'",
                        _ => $"{tableColumn} not like N'%{keyword}%'",
                    };
                }
                else
                {
                    query += type switch
                    {
                        "%a%" => $"{tableColumn} like N'%{keyword}%'",
                        "a%" => $"{tableColumn} like N'{keyword}%'",
                        "%a" => $"{tableColumn} like N'%{keyword}'",
                        "=" => $"{tableColumn}='{keyword}'",
                        ">" => $"{tableColumn}>'{keyword}'",
                        "<" => $"{tableColumn}<'{keyword}'",
                        ">=" => $"{tableColumn}>='{keyword}'",
                        "<=" => $"{tableColumn}<='{keyword}'",
                        _ => $"{tableColumn} like N'%{keyword}%'",
                    };
                }
            }

            if (translateType != 100)
                query += $" and Type={translateType}";

            if (languageId != 0)
                query += $" and LanguageId={languageId}";



            var data = await db.SystemTranslate.FromSqlRaw(query).Include(a => a.SystemLanguage).OrderByDescending(a => a.Id).ToPagedListAsync(pageNum, pageSize);

            _memoryCache.Set("TranslateSearchQuery", query);

            ViewData["Data"] = data;
            ViewData["Input"] = input;
            ViewData["LanguageId"] = languageId;
            ViewData["TranslateType"] = translateType;

            return PartialView("~/Views/Settings/Search/SystemTranslate.cshtml");
        }
        #endregion

        #region SystemHelp
        //public async Task<IActionResult> SystemHelp(int? p, int? size)
        //{
        //    int pageNum = p ?? 1;
        //    int pageSize = size ?? 15;

        //    ViewData["Data"] = await db.SystemHelp.Where(a => !a.ValidTo.HasValue)
        //        .Include(a => a.SystemTranslate).ThenInclude(a => a.SystemLanguage).Include(a => a.ApplicationUser)
        //        .OrderByDescending(a => a.Id).ToPagedListAsync(pageNum, pageSize);
        //    return View();
        //}
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Help List")]
        [ActionFunction("System Help")]
        public IActionResult SystemHelp()
        {
            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Help Kendo Grid")]
        [ActionFunction("System Help")]
        public async Task<IActionResult> SystemHelp_Read([DataSourceRequest] DataSourceRequest request)
        {

            return Json(await db.SystemHelp.Where(a => !a.ValidTo.HasValue)
                .Include(a => a.SystemTranslate).ThenInclude(a => a.SystemLanguage).Include(a => a.ApplicationUser)
                .Select(a => new SystemHelpListVM
                {
                    AdminName = a.ApplicationUser.Firstname + " " + a.ApplicationUser.Lastname,
                    Id = a.Id,
                    RegionShortName = a.SystemTranslate.SystemLanguage.RegionShortName.ToLowerInvariant(),
                    SystemTranslateId = a.SystemTranslateId,
                    TranslateKey = a.SystemTranslate.Key,
                    ValidFrom = a.ValidFrom,
                    ValidTo = a.ValidTo
                }).OrderByDescending(a => a.Id).ToDataSourceResultAsync(request));
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Get Help History (Ajax)")]
        [ActionFunction("System Help")]
        public async Task<IActionResult> GetHelpHistory(long id)
        {
            return PartialView("_SystemHelpHistory", await db.SystemHelp.Include(a => a.ApplicationUser).Where(a => a.SystemTranslateId.Equals(id)).OrderBy(a => a.ValidFrom).ToListAsync());
        }

        [HttpGet("{controller}/{action}/{translateId}")]
        [Display(Name = "Create System Help")]
        public async Task<IActionResult> CreateSystemHelp(string translateId, string returnUrl)
        {
            if (string.IsNullOrWhiteSpace(translateId)) return BadRequest();

            ViewData["ReturnUrl"] = returnUrl;

            var item = await db.SystemTranslate.Include(a => a.SystemLanguage).SingleOrDefaultAsync(a => a.RowId.Equals(translateId));
            if (item == null) return NotFound();

            ViewData["TranslateInfo"] = item;
            ViewData["History"] = await db.SystemHelp.Include(a => a.ApplicationUser).Where(a => a.SystemTranslateId.Equals(item.Id)).OrderBy(a => a.ValidFrom).ToListAsync();
            return View("~/Views/Settings/Create/SystemHelp.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create System Help")]
        [ActionFunction("System Help")]
        public async Task<IActionResult> CreateSystemHelp(SystemHelp h, string SystemTranslateRowId)
        {
            if (ModelState.IsValid)
            {
                var lastItem = await db.SystemHelp.SingleOrDefaultAsync(a => a.SystemTranslateId.Equals(h.SystemTranslateId) && !a.ValidTo.HasValue);
                if (lastItem != null)
                {
                    if (lastItem.Content.Equals(h.Content))
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["Your content is duplicate."].ToString()));
                        return Redirect(Request.Headers["Referer"].ToString());
                    }

                    lastItem.ValidTo = DateTime.Now;
                    db.Update(lastItem);
                }

                h.UserId = _userManager.GetUserId(User);
                db.Add(h);
                try
                {
                    await db.SaveChangesAsync();

                    //create workflow info and first step
                    //var routeInfo = await _routeService.FindFunctionIdAndRouteIdByRouteName("Create System Help");
                    //await _workflowInfoService.CreateWorkflow(3, _userManager.GetUserId(User), "Initial Step", routeInfo.FunctionId.Value, routeInfo.RouteId,
                    //    "Test from controller", "<h2>Created from settings controller<h2/>", string.Empty, new List<string> { _userManager.GetUserId(User) },
                    //    new List<Application.Library.DTO.WorkflowStepDataDTO>
                    //    {
                    //        new Application.Library.DTO.WorkflowStepDataDTO
                    //        {
                    //            PropertyName = "Id", PropertyType = WorkflowStepDataPropType.PrimaryKey, PropertyValue = h.Id.ToString()
                    //        },
                    //        new Application.Library.DTO.WorkflowStepDataDTO
                    //        {
                    //             PropertyName = "SystemTranslateRowId", PropertyType = WorkflowStepDataPropType.RowId, PropertyValue = SystemTranslateRowId
                    //        }
                    //    });

                    //create next step

                    //await _workflowStepService.UpdateStatus("239", 3, _userManager.GetUserId(User), 1, WorkflowStepStatus.Approve);

                    //await _workflowStepService.CreateNextStep("239", 3, _userManager.GetUserId(User), 2, "Step 2", "Step 2 message", "<h2>Created from settings controller<h2/>", string.Empty, new List<string> { _userManager.GetUserId(User) },
                    //    new List<Application.Library.DTO.WorkflowStepDataDTO>
                    //    {
                    //        new Application.Library.DTO.WorkflowStepDataDTO
                    //        {
                    //            PropertyName = "Id", PropertyType = WorkflowStepDataPropType.PrimaryKey, PropertyValue = h.Id.ToString()
                    //        },
                    //        new Application.Library.DTO.WorkflowStepDataDTO
                    //        {
                    //             PropertyName = "SystemTranslateRowId", PropertyType = WorkflowStepDataPropType.RowId, PropertyValue = SystemTranslateRowId
                    //        }
                    //    }, null);

                    //close workflow
                    // await _workflowInfoService.CloseWorkflow("239", 3, _userManager.GetUserId(User), WorkflowStepStatus.Approve);

                    //await _unitOfWork.CommitAsync();

                    TempData.Put("Notification", _notification.GlobalSuccess());
                }
                catch (Exception e)
                {
                    TempData.Put("Notification", _notification.GlobalException(e));
                }
            }
            else
                TempData.Put("Notification", _notification.GlobalFormInvalid());

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit System Help")]
        [ActionFunction("System Help")]
        public async Task<IActionResult> EditSystemHelp(long? id)
        {
            if (!id.HasValue) return BadRequest();

            var item = await db.SystemHelp.FindAsync(id.Value);
            if (item == null) return NotFound();

            return View("~/Views/Settings/Edit/SystemHelp.cshtml", item);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Help")]
        [ActionFunction("System Help")]
        public async Task<IActionResult> EditSystemHelp(SystemHelp h)
        {
            if (ModelState.IsValid)
            {
                var item = await db.SystemHelp.FindAsync(h.Id);
                item.Content = h.Content;
                item.UserId = _userManager.GetUserId(User);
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

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Delete System Help")]
        [ActionFunction("System Help")]
        public async Task<IActionResult> DeleteSystemHelp(long? id)
        {
            if (!id.HasValue) return BadRequest();

            var item = await db.SystemHelp.FindAsync(id.Value);
            if (item == null) return NotFound();

            db.Remove(item);
            try
            {
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        #region LoginSlider
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Login Page Slider")]
        [ActionFunction("Login Page Slider Management")]
        public async Task<IActionResult> LoginSlider()
        {
            var languages = await db.SystemLanguage.AsNoTracking().Where(a => a.IsActive).ToListAsync();
            ViewData["Languages"] = languages;
            var languageId = languages.Single(a => a.Name.Equals(culture)).Id;

            if (await db.SystemLoginSlider.AnyAsync(a => a.LanguageId.Equals(languageId)))
                ViewData["Sequence"] = await db.SystemLoginSlider.AsNoTracking().Where(a => a.LanguageId.Equals(languageId)).MaxAsync(a => a.Sequence) + 1;
            else
                ViewData["Sequence"] = 1;

            return View(await db.SystemLoginSlider.AsNoTracking().Where(a => a.LanguageId.Equals(languageId)).OrderBy(a => a.Sequence).ToListAsync());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Login Page Slide")]
        [ActionFunction("Login Page Slider Management")]
        public async Task<IActionResult> CreateLoginSlider(SystemLoginSlider s, IFormFile picture)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }
            if (picture == null)
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["Please select an image."].ToString()));
                return Redirect(Request.Headers["Referer"].ToString());
            }

            if (picture.Length > 1024000)
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["The maximum size allowed for this image is 1 MB."].ToString()));
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var validTypes = new string[] { "image/jpeg", "image/png", "image/webp" };

            if (!validTypes.Contains(picture.ContentType))
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["This image type is not allowed."].ToString()));
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var fileName = Path.GetRandomFileName() + Path.GetExtension(picture.FileName).ToLower();
            var path = Path.Combine(_environment.WebRootPath, "img\\slider", fileName);

            if (!Directory.Exists(Path.Combine(_environment.WebRootPath, "img\\slider")))
            {
                Directory.CreateDirectory(Path.Combine(_environment.WebRootPath, "img\\slider"));
            }

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await picture.CopyToAsync(stream);
            }

            try
            {
                s.Image = fileName;
                db.Add(s);
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Login Page Slide")]
        [ActionFunction("Login Page Slider Management")]
        public async Task<IActionResult> EditLoginSlider(long id)
        {
            return PartialView("~/Views/Settings/Edit/LoginSlider.cshtml", await db.SystemLoginSlider.FindAsync(id));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Login Page Slide")]
        [ActionFunction("Login Page Slider Management")]
        public async Task<IActionResult> EditLoginSlider(SystemLoginSlider s, IFormFile picture)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var languageId = await _systemLanguageService.GetLanguageIdByCultureName(culture);
            if (await db.SystemLoginSlider.AnyAsync(a => a.Sequence.Equals(s.Sequence) && !a.Id.Equals(s.Id) && a.LanguageId.Equals(languageId.Value)))
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["The sequence field is duplicate."].ToString()));
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var item = await db.SystemLoginSlider.FindAsync(s.Id);

            if (picture != null)
            {
                if (picture.Length > 1024000)
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["The maximum size allowed for this image is 1 MB."].ToString()));
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                var validTypes = new string[] { "image/jpeg", "image/png", "image/webp" };

                if (!validTypes.Contains(picture.ContentType))
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["This image type is not allowed."].ToString()));
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                var fileName = Path.GetRandomFileName() + Path.GetExtension(picture.FileName).ToLower();
                var path = Path.Combine(_environment.WebRootPath, "img\\slider", fileName);

                if (!Directory.Exists(Path.Combine(_environment.WebRootPath, "img\\slider")))
                    Directory.CreateDirectory(Path.Combine(_environment.WebRootPath, "img\\slider"));

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await picture.CopyToAsync(stream);
                }

                string oldPic = Path.Combine(_environment.WebRootPath, "img\\slider", item.Image);
                if (System.IO.File.Exists(oldPic))
                    System.IO.File.Delete(oldPic);

                item.Image = fileName;
            }

            item.Sequence = s.Sequence;
            item.Title = s.Title;
            item.Description = s.Description;
            item.Url = s.Url;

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
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Delete Login Slide")]
        [ActionFunction("Login Page Slider Management")]
        public async Task<IActionResult> DeleteLoginSlide(long? id)
        {
            if (!id.HasValue) return BadRequest();

            var item = await db.SystemLoginSlider.FindAsync(id.Value);
            if (item == null) return NotFound();

            db.Remove(item);
            try
            {
                await db.SaveChangesAsync();

                string imgPath = Path.Combine(_environment.WebRootPath, "img\\slider", item.Image);
                if (System.IO.File.Exists(imgPath))
                    System.IO.File.Delete(imgPath);

                TempData.Put("Notification", _notification.GlobalSuccess());
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        #region SystemModel
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Models")]
        [ActionFunction("System Models")]
        public IActionResult SystemModel()
        {
            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Models Kendo Grid")]
        [ActionFunction("System Models")]
        public async Task<IActionResult> SystemModel_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(await db.SystemModel.AsNoTracking().OrderBy(a => a.Name).ToDataSourceResultAsync(request));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create System Model")]
        [ActionFunction("System Models")]
        public async Task<IActionResult> CreateSystemModel(SystemModel s)
        {
            if (ModelState.IsValid)
            {
                s.IsSystemic = false;
                db.Add(s);
                try
                {
                    await db.SaveChangesAsync();
                    TempData.Put("Notification", _notification.GlobalSuccess());
                    return RedirectToAction(nameof(SystemModelProperties), new { id = s.RowId });
                }
                catch (Exception e)
                {
                    TempData.Put("Notification", _notification.GlobalException(e));
                }
            }
            else
                TempData.Put("Notification", _notification.GlobalFormInvalid());
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit System Model")]
        [ActionFunction("System Models")]
        public async Task<IActionResult> EditSystemModel(string id)
        {
            var item = await db.SystemModel.SingleAsync(a => a.RowId.Equals(id));

            ViewData["Properties"] = await db.SystemModelProperties.AsNoTracking().Where(a => a.SystemModelId.Equals(item.Id)).OrderBy(a => a.Name).ToListAsync();

            return PartialView("~/Views/Settings/Edit/SystemModel.cshtml", item);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Model")]
        [ActionFunction("System Models")]
        public async Task<IActionResult> EditSystemModel(SystemModel s)
        {
            if (ModelState.IsValid)
            {
                var item = await db.SystemModel.FindAsync(s.Id);

                item.Name = s.Name;
                item.Path = s.Path;
                item.DefaultSelectedProperty = s.DefaultSelectedProperty;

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
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Delete System Model")]
        [ActionFunction("System Models")]
        public async Task<IActionResult> DeleteSystemModel(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return NotFound();

            var item = await db.SystemModel.FirstOrDefaultAsync(a => a.RowId.Equals(id));

            if (item == null) return NotFound();

            db.Remove(item);
            try
            {
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        #region SystemModelProperties

        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Model Properties")]
        [ActionFunction("System Model Properties")]
        public async Task<IActionResult> SystemModelProperties(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return NotFound();

            var systemModel = await db.SystemModel.AsNoTracking().FirstAsync(a => a.RowId.Equals(id));
            ViewData["SystemModelInfo"] = systemModel;

            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Model Properties Kendo Grid")]
        [ActionFunction("System Model Properties")]
        public async Task<IActionResult> SystemModelProperties_Read([DataSourceRequest] DataSourceRequest request, string id)
        {
            var systemModel = await db.SystemModel.AsNoTracking().FirstAsync(a => a.RowId.Equals(id));
            return Json(await db.SystemModelProperties.AsNoTracking().Where(a => a.SystemModelId.Equals(systemModel.Id)).OrderBy(a => a.Name).ToDataSourceResultAsync(request));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create System Model Property")]
        [ActionFunction("System Model Properties")]
        public async Task<IActionResult> CreateSystemModelProperty(SystemModelProperty s)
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
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit System Model Property")]
        [ActionFunction("System Model Properties")]
        public async Task<IActionResult> EditSystemModelProperty(string id)
        {
            return PartialView("~/Views/Settings/Edit/SystemModelProperty.cshtml", await db.SystemModelProperties.SingleAsync(a => a.RowId.Equals(id)));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Model Property")]
        [ActionFunction("System Model Properties")]
        public async Task<IActionResult> EditSystemModelProperty(SystemModelProperty s)
        {
            if (ModelState.IsValid)
            {
                var item = await db.SystemModelProperties.FindAsync(s.Id);

                item.Name = s.Name;
                item.Type = s.Type;
                item.RelationType = s.RelationType;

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
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Delete System Model Property")]
        [ActionFunction("System Model Properties")]
        public async Task<IActionResult> DeleteSystemModelProperty(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return NotFound();

            var item = await db.SystemModelProperties.FirstOrDefaultAsync(a => a.RowId.Equals(id));

            if (item == null) return NotFound();

            db.Remove(item);
            try
            {
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion
    }
}
