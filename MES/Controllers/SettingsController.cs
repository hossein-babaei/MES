using Helpers;
using MES.Domain.Models;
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
using System.IO;
using System.Linq;
using System.Threading.Tasks;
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
using MES.Application.ViewModels.System;
using MES.Mvc.Helpers;
using Microsoft.AspNetCore.SignalR;
using MES.Hubs;

namespace MES.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class SettingsController : BaseController
    {
        private readonly IReadTranslates _rt;
        private readonly IWebHostEnvironment _environment;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ISystemLanguageService _systemLanguageService;
        private readonly ISystemRouteService _routeService;
        private readonly IWorkflowInfoService _workflowInfoService;
        private readonly IWorkflowStepService _workflowStepService;
        private readonly IMemoryCache _memoryCache;
        private readonly ISystemTranslateService _systemTranslateService;
        private readonly ISystemHelpService _systemHelpService;
        private readonly ISystemLoginSliderService _systemLoginSliderService;
        private readonly ISystemModelService _systemModelService;
        private readonly ISystemModelPropertyService _systemModelPropertyService;
        private readonly ISystemSearchModelService _systemSearchModelService;
        private readonly IViewEngineService _viewEngineService;


        public SettingsController(
            IReadTranslates rt,
            IHubContext<SystemHub> systemHub,
            IWebHostEnvironment environment,
            GenerateViewNotification notification,
            UserManager<ApplicationUser> userManager,
            IUnitOfWork unitOfWork,
            ISystemLanguageService systemLanguageService,
            ISystemRouteService routeService,
            IWorkflowInfoService workflowInfoService,
            IWorkflowStepService workflowStepService,
            IStringLocalizer<MessageResource> localizer,
            IMemoryCache memoryCache,
            ISystemTranslateService systemTranslateService,
            ISystemHelpService systemHelpService,
            ISystemLoginSliderService systemLoginSliderService,
            ISystemModelService systemModelService,
            ISystemModelPropertyService systemModelPropertyService,
            IViewEngineService viewEngineService, ISystemSearchModelService systemSearchModelService) : base(unitOfWork, systemHub, localizer)
        {
            _rt = rt;
            _environment = environment;
            _notification = notification;
            _userManager = userManager;
            _systemLanguageService = systemLanguageService;
            _routeService = routeService;
            _workflowInfoService = workflowInfoService;
            _workflowStepService = workflowStepService;
            _memoryCache = memoryCache;
            _systemTranslateService = systemTranslateService;
            _systemHelpService = systemHelpService;
            _systemLoginSliderService = systemLoginSliderService;
            _systemModelService = systemModelService;
            _systemModelPropertyService = systemModelPropertyService;
            _viewEngineService = viewEngineService;
            _systemSearchModelService = systemSearchModelService;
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

            long? languageId = await _systemLanguageService.GetLanguageIdByCultureName(culture);
            if (languageId.HasValue)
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
        [ActionFunction("System Language", "SystemLanguageViewModel")]
        public async Task<IActionResult> SystemLanguage()
        {
            return View(await _systemLanguageService.Get());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Language Search")]
        [ActionFunction("System Language", "SystemLanguageViewModel")]
        public async Task<IActionResult> SystemLanguage_Search(PagedListRequestModel request)
        {
            return PartialView("~/Views/Settings/SystemLanguage_Search.cshtml", await _systemLanguageService.GetSearchData(request));
        }

        [HttpGet]
        [Display(Name = "Create System Language")]
        public async Task<IActionResult> CreateSystemLanguage()
        {
            var currentLanguages = await _systemLanguageService.Get();

            GetCultures cultures = new GetCultures();
            var cultureList = cultures.GetAll().Where(a => !currentLanguages.Select(x => x.Name).Contains(a.Name)).OrderBy(a => a.Name).ToList();

            var firstItem = cultureList.First();
            var model = new SystemLanguageViewModel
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
        [ActionFunction("System Language", "SystemLanguageViewModel")]
        public async Task<IActionResult> CreateSystemLanguage(SystemLanguageViewModel s)
        {
            if (ModelState.IsValid)
            {
                var result = TranslateMessage(await _systemLanguageService.Create(s));
                try
                {
                    await SaveChanges();

                    result.AddRange(TranslateMessage(await _systemTranslateService.CreateSystemTranslateForNewLanguage(s.Id)));
                    await SaveChanges();

                    result.Add(SuccessMessage());
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }
                TempData.Put("NotificationList", result);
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
            var currentLanguages = await _systemLanguageService.Get();

            currentLanguages = currentLanguages.Where(a => !a.RowId.Equals(id)).ToList();

            GetCultures cultures = new();
            ViewData["CultureList"] = cultures.GetAll().Where(a => !currentLanguages.Select(a => a.Name).Contains(a.Name)).OrderBy(a => a.Name).ToList();

            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Settings/Edit/SystemLanguage.cshtml", await _systemLanguageService.Find(id), ViewEngineDataCacheLocation.Model));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Language")]
        [ActionFunction("System Language", "SystemLanguageViewModel")]
        public async Task<IActionResult> EditSystemLanguage(SystemLanguageViewModel s)
        {
            var result = TranslateMessage(await _systemLanguageService.Update(s));
            try
            {
                await SaveChanges();
                result.Add(SuccessMessage());
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }

            return RedirectToAction(nameof(SystemLanguage));
        }
        #endregion

        #region SystemTranslate
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Translate List")]
        [ActionFunction("System Translate", "SystemTranslateManagementViewModel")]
        public async Task<IActionResult> SystemTranslate(int? p, int? size)
        {
            ViewData["Languages"] = await _systemLanguageService.GetActiveLanguages();
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _systemTranslateService.GetManagementData(pageNum, pageSize);
            ViewData["Html"] = await _viewEngineService.RenderViewToStringAsync(ControllerContext, ViewData, "~/Views/Settings/SystemTranslate.cshtml", new SystemTranslateManagementViewModel(), ViewEngineDataCacheLocation.None);
            return View("View");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Translate Search")]
        [ActionFunction("System Translate", "SystemTranslateManagementViewModel")]
        public async Task<IActionResult> SystemTranslate_Search(PagedListRequestModel request)
        {
            ViewData["Data"] = await _systemTranslateService.GetManagementData(request);

            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Settings/SystemTranslate_Search.cshtml", new SystemTranslateManagementViewModel(), ViewEngineDataCacheLocation.None));
        }

        [HttpGet]
        [Display(Name = "Create System Translate")]
        public async Task<IActionResult> CreateSystemTranslate()
        {
            ViewData["Languages"] = await _systemLanguageService.GetActiveLanguages();
            return Ok(await _viewEngineService.RenderPartialToStringAsync(ControllerContext, ViewData, "~/Views/Settings/Create/SystemTranslate.cshtml", new SystemTranslateViewModel(), ViewEngineDataCacheLocation.None));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create System Translate")]
        [ActionFunction("System Translate", "SystemTranslateViewModel")]
        public async Task<IActionResult> CreateSystemTranslate(SystemTranslateViewModel t)
        {
            if (ModelState.IsValid)
            {
                // checking duplicate
                if (await _systemTranslateService.Any(t.Key, t.Type, t.LanguageId.Value))
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["This translation has already been inserted."].ToString()));
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                t.SystemType = (SystemTranslateSystemTypes)t.Type;
                var result = TranslateMessage(await _systemTranslateService.Create(t));
                try
                {
                    await SaveChanges();
                    result.Add(SuccessMessage());
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }
                TempData.Put("NotificationList", result);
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
            ViewData["Languages"] = await _systemLanguageService.GetActiveLanguages();

            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Settings/Edit/SystemTranslate.cshtml", await _systemTranslateService.Find(id), ViewEngineDataCacheLocation.Model));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Translate")]
        [ActionFunction("System Translate", "SystemTranslateViewModel")]
        public async Task<IActionResult> EditSystemTranslate(SystemTranslateViewModel t)
        {
            // checking duplicate
            if (!await _systemTranslateService.Any(t.Id, t.Key, t.Type, t.LanguageId.Value))
            {
                var result = TranslateMessage(await _systemTranslateService.Update(t));
                try
                {
                    await SaveChanges($"{nameof(SystemTranslateViewModel)}-{t.Id}");
                    result.Add(SuccessMessage());
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }
                TempData.Put("NotificationList", result);
            }
            else
                TempData.Put("Notification", _notification.CustomError(_localizer["This translation has already been inserted."].ToString()));

            return Redirect(Request.Headers["Referer"].ToString());
        }


        /// <summary>
        /// The task of this method is to read the keys inserted in the program and save them in the database.
        /// </summary>
        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Update System Translate Keys")]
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
            var data = await _systemTranslateService.GetSystemTranslates(languageId);

            //getting system languages as list
            var languages = new List<SystemLanguageViewModel>();
            if (languageId != 0)
                languages.Add(await _systemLanguageService.Find(languageId));
            else
                languages.AddRange(await _systemLanguageService.Get());

            var controllerMessages = data.Where(a => a.Type.Equals(SystemTranslateTypes.ControllerMessages)).ToList();
            var dataAnnotations = data.Where(a => a.Type.Equals(SystemTranslateTypes.DataAnnotations)).ToList();
            var viewsAndContents = data.Where(a => a.Type.Equals(SystemTranslateTypes.ViewsAndContents) || a.Type.Equals(SystemTranslateTypes.NavigationMap)).ToList();
            var pageTitles = data.Where(a => a.Type.Equals(SystemTranslateTypes.PageTitle)).ToList();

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

            return Json(await _systemTranslateService.GetGroupTranslateData(keyword, languageId));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Group Annotation Translate")]
        [ActionFunction("System Translate")]
        public async Task<IActionResult> SaveGroupAnnotationTranslate(string idList, string newTranslate)
        {
            var result = TranslateMessage(await _systemTranslateService.SaveGroupTranslate(idList, newTranslate));

            try
            {
                await SaveChanges();

                result.Add(SuccessMessage());
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }
            TempData.Put("NotificationList", result);

            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        #region MassTranslation
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Mass Translation List")]
        [ActionFunction("System Mass Translation", "MassTranslationViewModel")]
        public async Task<IActionResult> MassTranslation(int? p, int? size)
        {
            ViewData["Languages"] = await _systemLanguageService.GetActiveLanguages();
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _systemTranslateService.GetMassTranslationData(pageNum, pageSize);
            ViewData["Html"] = await _viewEngineService.RenderViewToStringAsync(ControllerContext, ViewData, "~/Views/Settings/MassTranslation.cshtml", new MassTranslationViewModel(), ViewEngineDataCacheLocation.None);
            return View("View");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Mass Translation Serach")]
        [ActionFunction("System Mass Translation", "MassTranslationViewModel")]
        public async Task<IActionResult> MassTranslation_Search(PagedListRequestModel request)
        {
            var data = await _systemTranslateService.GetMassTranslationData(request);

            ViewData["Data"] = data;

            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Settings/MassTranslation_Search.cshtml", new MassTranslationViewModel(), ViewEngineDataCacheLocation.None));
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit System Mass Translate")]
        [ActionFunction("System Mass Translation")]
        public async Task<IActionResult> EditMassTranslate(string id)
        {
            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Settings/Edit/MassTranslation.cshtml", await _systemTranslateService.GetMassEditItem(id), ViewEngineDataCacheLocation.Model));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Mass Translate")]
        [ActionFunction("System Mass Translation", "MassTranslationViewModel")]
        public async Task<IActionResult> EditMassTranslate(MassTranslationViewModel t)
        {
            var result = TranslateMessage(await _systemTranslateService.EditMassTranslation(t));
            if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                try
                {
                    await SaveChanges($"{nameof(MassTranslationViewModel)}-{t.RowId}");
                    result.Add(SuccessMessage());
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }

            TempData.Put("NotificationList", result);

            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        #region SystemHelp
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Help List")]
        [ActionFunction("System Help", "SystemHelpManagementViewModel")]
        public async Task<IActionResult> SystemHelp(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _systemHelpService.GetAll(pageNum, pageSize);

            return View();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Help Search")]
        [ActionFunction("System Help", "PagedListRequestModel")]
        public async Task<IActionResult> SystemHelp_Search(PagedListRequestModel request)
        {
            var data = await _systemHelpService.GetAll(request);

            ViewData["Data"] = data;
            return PartialView();
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Get Help History (Ajax)")]
        [ActionFunction("System Help")]
        public async Task<IActionResult> GetHelpHistory(long id)
        {
            return PartialView("_SystemHelpHistory", await _systemHelpService.GetHelpHistory(id));
        }

        [HttpGet("{controller}/{action}/{translateId}")]
        [Display(Name = "Create System Help")]
        public async Task<IActionResult> CreateSystemHelp(string translateId, string returnUrl)
        {
            if (string.IsNullOrWhiteSpace(translateId)) return BadRequest();

            ViewData["ReturnUrl"] = returnUrl;

            var item = await _systemTranslateService.GetManagementItem(translateId);
            if (item == null) return NotFound();

            ViewData["TranslateInfo"] = item;
            ViewData["History"] = await _systemHelpService.GetHelpHistory(item.Id);
            return View("~/Views/Settings/Create/SystemHelp.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create System Help")]
        [ActionFunction("System Help", "SystemHelpViewModel")]
        public async Task<IActionResult> CreateSystemHelp(SystemHelpViewModel h)
        {
            if (ModelState.IsValid)
            {
                h.UserId = _userManager.GetUserId(User);
                var result = TranslateMessage(await _systemHelpService.CreateWithLastCheck(h));
                try
                {
                    await SaveChanges();
                    result.Add(SuccessMessage());
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }

                TempData.Put("NotificationList", result);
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

            var item = await _systemHelpService.Find(id.Value);
            if (item == null) return NotFound();

            return View("~/Views/Settings/Edit/SystemHelp.cshtml", item);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Help")]
        [ActionFunction("System Help", "SystemHelpViewModel")]
        public async Task<IActionResult> EditSystemHelp(SystemHelpViewModel h)
        {
            if (ModelState.IsValid)
            {
                h.UserId = _userManager.GetUserId(User);
                var result = await _systemHelpService.Update(h);
                try
                {
                    await SaveChanges();
                    result.Add(SuccessMessage());
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }

                TempData.Put("NotificationList", result);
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

            var item = await _systemHelpService.Find(id.Value);
            if (item == null) return NotFound();

            var result = TranslateMessage(await _systemHelpService.Delete(id.Value));
            try
            {
                await SaveChanges();
                result.Add(SuccessMessage());
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }
            TempData.Put("NotificationList", result);

            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        #region LoginSlider
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Login Page Slider")]
        [ActionFunction("Login Page Slider Management", "SystemLoginSliderViewModel")]
        public async Task<IActionResult> LoginSlider()
        {
            var languages = await _systemLanguageService.GetActiveLanguages();
            ViewData["Languages"] = languages;
            var languageId = languages.Single(a => a.Name.Equals(culture)).Id;

            if (await _systemLoginSliderService.Any(languageId))
                ViewData["Sequence"] = await _systemLoginSliderService.MaxSequence(languageId) + 1;
            else
                ViewData["Sequence"] = 1;

            return View(await _systemLoginSliderService.GetByLanguageId(languageId));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Login Page Slide")]
        [ActionFunction("Login Page Slider Management", "SystemLoginSliderViewModel")]
        public async Task<IActionResult> CreateLoginSlider(SystemLoginSliderViewModel s, IFormFile picture)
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

            s.Image = fileName;
            var result = TranslateMessage(await _systemLoginSliderService.Create(s));
            try
            {
                await SaveChanges();
                result.Add(SuccessMessage());
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }
            TempData.Put("NotificationList", result);
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Login Page Slide")]
        [ActionFunction("Login Page Slider Management")]
        public async Task<IActionResult> EditLoginSlider(long id)
        {
            return PartialView("~/Views/Settings/Edit/LoginSlider.cshtml", await _systemLoginSliderService.Find(id));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Login Page Slide")]
        [ActionFunction("Login Page Slider Management", "SystemLoginSliderViewModel")]
        public async Task<IActionResult> EditLoginSlider(SystemLoginSliderViewModel s, IFormFile picture)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var languageId = await _systemLanguageService.GetLanguageIdByCultureName(culture);
            if (await _systemLoginSliderService.Any(s.Id, s.Sequence, languageId.Value))
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["The sequence field is duplicate."].ToString()));
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var item = await _systemLoginSliderService.Find(s.Id);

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

                s.Image = fileName;
            }

            var result = TranslateMessage(await _systemLoginSliderService.Update(s));

            try
            {
                await SaveChanges();
                result.Add(SuccessMessage());
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }
            TempData.Put("NotificationList", result);
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Delete Login Slide")]
        [ActionFunction("Login Page Slider Management")]
        public async Task<IActionResult> DeleteLoginSlide(long? id)
        {
            if (!id.HasValue) return BadRequest();

            var item = await _systemLoginSliderService.Find(id.Value);
            if (item == null) return NotFound();

            var result = TranslateMessage(await _systemLoginSliderService.Delete(id.Value));
            try
            {
                await SaveChanges();

                string imgPath = Path.Combine(_environment.WebRootPath, "img\\slider", item.Image);
                if (System.IO.File.Exists(imgPath))
                    System.IO.File.Delete(imgPath);

                result.Add(SuccessMessage());
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }
            TempData.Put("NotificationList", result);

            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        #region SystemModel
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Models")]
        [ActionFunction("System Models", "SystemModelViewModel")]
        public async Task<IActionResult> SystemModel(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _systemModelService.GetAll(pageNum, pageSize);

            return View();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Models Search")]
        [ActionFunction("System Models", "PagedListRequestModel")]
        public async Task<IActionResult> SystemModel_Search(PagedListRequestModel request)
        {
            var data = await _systemModelService.GetAll(request);

            ViewData["Data"] = data;
            return PartialView();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create System Model")]
        [ActionFunction("System Models", "SystemModelViewModel")]
        public async Task<IActionResult> CreateSystemModel(SystemModelViewModel s)
        {
            if (ModelState.IsValid)
            {
                s.IsSystemic = false;
                var result = TranslateMessage(await _systemModelService.Create(s));
                try
                {
                    await SaveChanges();
                    result.Add(SuccessMessage());
                    TempData.Put("NotificationList", result);
                    return RedirectToAction(nameof(SystemModelProperties), new { id = s.RowId });
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                    TempData.Put("NotificationList", result);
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
            var item = await _systemModelService.Find(id);

            ViewData["Properties"] = await _systemModelPropertyService.GetModelProperties(item.Id);

            return PartialView("~/Views/Settings/Edit/SystemModel.cshtml", item);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Model")]
        [ActionFunction("System Models", "SystemModelViewModel")]
        public async Task<IActionResult> EditSystemModel(SystemModelViewModel s)
        {
            if (ModelState.IsValid)
            {
                var result = TranslateMessage(await _systemModelService.Update(s));

                try
                {
                    await SaveChanges();
                    result.Add(SuccessMessage());
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }
                TempData.Put("NotificationList", result);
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

            var result = TranslateMessage(await _systemModelService.Delete(id));
            try
            {
                await SaveChanges();
                result.Add(SuccessMessage());
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }
            TempData.Put("NotificationList", result);

            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        #region SystemModelProperties

        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Model Properties")]
        [ActionFunction("System Model Properties", "SystemModelPropertyViewModel")]
        public async Task<IActionResult> SystemModelProperties(string id, int? p, int? size)
        {
            if (string.IsNullOrWhiteSpace(id)) return NotFound();

            var systemModelId = await _systemModelService.GetIdByRowId(id);
            if (!systemModelId.HasValue)
                return NotFound();

            ViewData["SystemModelRowId"] = id;

            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _systemModelPropertyService.GetAll(systemModelId.Value, pageNum, pageSize);

            return View();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Model Properties Search")]
        [ActionFunction("System Model Properties", "PagedListRequestModel")]
        public async Task<IActionResult> SystemModelProperties_Search(PagedListRequestModel request, string id)
        {
            var systemModelId = await _systemModelService.GetIdByRowId(id);
            if (!systemModelId.HasValue)
                return NotFound();

            ViewData["SystemModelRowId"] = id;

            var data = await _systemModelPropertyService.GetAll(systemModelId.Value, request);

            ViewData["Data"] = data;
            return PartialView();
        }


        [HttpGet]
        [Display(Name = "Create System Model Property")]
        public async Task<IActionResult> CreateSystemModelProperty(string modelId)
        {
            ViewData["SystemModelInfo"] = await _systemModelService.Find(modelId);
            return PartialView("~/Views/Settings/Create/SystemModelProperty.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create System Model Property")]
        [ActionFunction("System Model Properties", "SystemModelPropertyViewModel")]
        public async Task<IActionResult> CreateSystemModelProperty(SystemModelPropertyViewModel s)
        {
            if (ModelState.IsValid)
            {
                var result = TranslateMessage(await _systemModelPropertyService.Create(s));
                try
                {
                    await SaveChanges();
                    result.Add(SuccessMessage());
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }
                TempData.Put("NotificationList", result);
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
            return PartialView("~/Views/Settings/Edit/SystemModelProperty.cshtml", await _systemModelPropertyService.Find(id));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Model Property")]
        [ActionFunction("System Model Properties", "SystemModelPropertyViewModel")]
        public async Task<IActionResult> EditSystemModelProperty(SystemModelPropertyViewModel s)
        {
            if (ModelState.IsValid)
            {
                var result = TranslateMessage(await _systemModelPropertyService.Update(s));
                try
                {
                    await SaveChanges();
                    result.Add(SuccessMessage());
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }
                TempData.Put("NotificationList", result);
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

            var result = TranslateMessage(await _systemModelPropertyService.Delete(id));
            try
            {
                await SaveChanges();
                result.Add(SuccessMessage());
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }
            TempData.Put("NotificationList", result);
            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        #region SystemSearchModel
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Search Models")]
        [ActionFunction("System Search Models")]
        public IActionResult SystemSearchModel()
        {
            return Content("");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Search Models Search")]
        [ActionFunction("System Search Models", "PagedListRequestModel")]
        public async Task<IActionResult> SystemSearchModel_Search(PagedListRequestModel request)
        {

            ViewData["Data"] = await _systemSearchModelService.Get(request);

            return Ok(await _viewEngineService.RenderPartialToStringAsync
                (ControllerContext, ViewData, "~/Views/Settings/SystemSearchModel_Search.cshtml", new SystemSearchModelViewModel(), ViewEngineDataCacheLocation.None));
        }
        #endregion
    }
}
