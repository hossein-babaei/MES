using Helpers;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;
using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System.Collections.Generic;
using MES.Application.Web.Interfaces;
using MES.Application.Web.Extensions;
using MES.Application.ViewModels.System;
using MES.Application.Library.Extenstions;
using MES.Mvc.Helpers;
using MES.Application.Interfaces.System;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;

namespace MES.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class FunctionController : BaseController
    {
        private readonly ApplicationDbContext db;
        private readonly IUnitOfWork _unitOfWork;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMemoryCacheEntryUpdater _memoryCacheEntryUpdater;
        private readonly ISystemRouteService _systemRouteService;
        private readonly ISystemSubModuleService _systemSubModuleService;
        private readonly ISystemFunctionService _systemFunctionService;
        private readonly ISystemLanguageService _systemLanguageService;

        public FunctionController(ApplicationDbContext context, IUnitOfWork unitOfWork, GenerateViewNotification notification, UserManager<ApplicationUser> userManager, IStringLocalizer<MessageResource> localizer, IMemoryCacheEntryUpdater memoryCacheEntryUpdater, ISystemRouteService systemRouteService, ISystemSubModuleService systemSubModuleService, ISystemFunctionService systemFunctionService, ISystemLanguageService systemLanguageService)
        {
            db = context;
            _unitOfWork = unitOfWork;
            _notification = notification;
            _userManager = userManager;
            _localizer = localizer;
            _memoryCacheEntryUpdater = memoryCacheEntryUpdater;
            _systemRouteService = systemRouteService;
            _systemSubModuleService = systemSubModuleService;
            _systemFunctionService = systemFunctionService;
            _systemLanguageService = systemLanguageService;
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System Functions")]
        [ActionFunction("System Function")]
        public IActionResult Index(/*int? p, int? size*/)
        {
            //int pageNum = p ?? 1;
            //int pageSize = size ?? PagedListDefaults.GetPageSize();

            //var languageId = await db.SystemLanguage.AsNoTracking().Where(a => a.Name.Equals(culture)).Select(a => a.Id).SingleAsync();

            //var data = from a in db.SystemFunction
            //           join b in db.SystemTranslate on a.Name equals b.Key
            //           where b.LanguageId.Value.Equals(languageId) && b.Type.Equals((byte)SystemTranslateTypes.Function)
            //           join c in db.SystemHelp on b.Id equals c.SystemTranslateId into cc
            //           from d in cc.DefaultIfEmpty()
            //           where d == null ? true : !d.ValidTo.HasValue
            //           select new SystemFunctionVM
            //           {
            //               Code = a.Code,
            //               Id = a.Id,
            //               Name = a.Name,
            //               Predecessor = a.Predecessor,
            //               TranslateId = b.Id,
            //               HelpLastEdit = d == null ? null : d.ValidFrom
            //           };

            //ViewData["Data"] = await data.AsNoTracking().OrderBy(a => a.Code).ToPagedListAsync(pageNum, pageSize);
            return View();
        }

        //[HttpGet]
        //[ActionType(SystemRouteTypes.Read)]
        //[Display(Name = "System Functions")]
        //public IActionResult Index()
        //{
        //    var b = db.SchedulerPlan.Where(o => o.IsActive == true );
        //    var q = $"{b.ToQueryString()} and RecursEvery = 1";
        //    var r = db.SchedulerPlan.FromSqlRaw(q);

        //    return View();
        //}

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Functions Kendo Grid")]
        [ActionFunction("System Function")]
        public async Task<IActionResult> Function_Read([DataSourceRequest] DataSourceRequest request)
        {
            var languageId = await db.SystemLanguage.AsNoTracking().Where(a => a.Name.Equals(culture)).Select(a => a.Id).SingleAsync();

            var data = from a in db.SystemFunction
                       join b in db.SystemTranslate on a.Name equals b.Key
                       where b.LanguageId.Value.Equals(languageId) && b.Type.Equals(SystemTranslateTypes.Function)
                       join c in db.SystemHelp on b.Id equals c.SystemTranslateId into cc
                       from d in cc.DefaultIfEmpty()
                       where d == null || !d.ValidTo.HasValue
                       select new SystemFunctionWithTranslateViewModel
                       {
                           Code = a.Code,
                           Id = a.Id,
                           Name = a.Name,
                           Predecessor = a.Predecessor,
                           TranslateId = b.Id,
                           TranslateRowId = b.RowId,
                           Url = db.SystemSecurityRoutes.Where(route => route.FunctionId.HasValue && route.FunctionId.Value.Equals(a.Id) && (route.Type.Equals(SystemRouteTypes.Read) || route.Type.Equals(SystemRouteTypes.Execute)))
                           .OrderBy(route => route.Type).Select(route => $"/{route.ControllerName}/{route.ActionName}{route.QueryString}").FirstOrDefault(),
                           HelpLastEdit = d == null ? null : d.ValidFrom
                       };

            return Json(await data.AsNoTracking().OrderBy(a => a.Code).ToDataSourceResultAsync(request));
        }

        [HttpGet]
        [Display(Name = "Create System Function")]
        public async Task<IActionResult> CreateSystemFunction()
        {
            var subModules = await _systemSubModuleService.Get();
            ViewData["SubModules"] =  subModules.OrderBy(a => a.Code).ToList();
            ViewData["Routes"] = await _systemRouteService.GetRoutesWithoutFunction();
            return PartialView("~/Views/Function/Create/SystemFunction.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create System Function")]
        [ActionFunction("System Function")]
        public async Task<IActionResult> CreateSystemFunction(CreateSystemFunctionViewModel f)
        {
            if (ModelState.IsValid)
            {
                //checking route
                if (f.Routes.Length == 0)
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["Please select at least one route."].ToString()));
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                // checking duplicate code
                if (await db.SystemFunction.AnyAsync(a => a.Code.Equals(f.Code)))
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["Your entered code is duplicate."].ToString()));
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                var result = new List<PresentationNotifierModel>();
                try
                {
                    result = TranslateMessage(await _systemFunctionService.CreateSystemFunctionWithTranslate(f, _userManager.GetUserId(User), culture));

                    if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                    {
                        //updating cache
                        await _memoryCacheEntryUpdater.UpdateSecurityRouteWithFunctionCache(culture);

                        result.Add(SuccessMessage());
                    }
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
        [Display(Name = "Edit System Function")]
        [ActionFunction("System Function")]
        public async Task<IActionResult> EditSystemFunction(long id)
        {
            var item = await _systemFunctionService.GetEditFunctionData(id, culture);

            var translateInfo = await db.SystemTranslate.AsNoTracking().FirstOrDefaultAsync(
               a => a.Key.Equals(item.Name) && a.Type.Equals(SystemTranslateTypes.Function) && a.LanguageId.Equals(db.SystemLanguage.AsNoTracking().Single(a => a.Name.Equals(culture)).Id));
            
            var subModules = await _systemSubModuleService.Get();
            ViewData["SubModules"] = subModules.OrderBy(a => a.Code).ToList();
            ViewData["Routes"] = await _systemRouteService.GetRoutesWithoutFunction(item.Routes);

            return PartialView("~/Views/Function/Edit/SystemFunction.cshtml", item);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit System Function")]
        [ActionFunction("System Function")]
        public async Task<IActionResult> EditSystemFunction(EditSystemFunctionViewModel f)
        {
            if (ModelState.IsValid)
            {
                var result = _systemFunctionService.EditSystemFunctionWithTranslate(f, culture);
                try
                {
                    await _unitOfWork.CommitAsync();

                    //updating cache
                    await _memoryCacheEntryUpdater.UpdateSecurityRouteWithFunctionCache(culture);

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
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Redirect To Function Route By Code (Ajax)")]
        [ActionFunction("System Function")]
        public async Task<IActionResult> RedirectByCode(string code)
        {
            var data = await _systemFunctionService.RedirectByCodeQuery(code);
            if (data != null)
                if (string.IsNullOrWhiteSpace(data.QueryString))
                    return Redirect($"{data.ControllerName}/{data.ActionName}");
                else
                    return Redirect($"{data.ControllerName}/{data.ActionName}{(data.QueryString.Contains('=') ? "?" : "/")}{data.QueryString}");

            TempData.Put("Notification", _notification.CustomError(_localizer["The code entered did not contain any results."].ToString()));
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Get System Functions As Json For Navigation Map (Ajax)")]
        [ActionFunction("System Function")]
        public async Task<JsonResult> GetFunctionsJsonForNavigationMap()
        {
            return Json(await _systemFunctionService.NavigationMapFunctions());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Get System Function Route By Type For Navigation Map (Ajax)")]
        [ActionFunction("System Function")]
        public async Task<JsonResult> GetFunctionRouteByType(int type, long id)
        {
            var item = await _systemRouteService.FunctionRouteByType(id, type.GetEnumValue<SystemRouteTypes>());

            if (item == null)
                return Json(new { msg = _localizer["Your selected system function has no url with this type."].ToString(), status = "error" });
            else
                return Json(new { url = item.Url, rowId = item.RowId, status = "success" });
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Get System Functions As Json For New Ticket (Ajax)")]
        [ActionFunction("System Function")]
        public async Task<JsonResult> GetFunctionBySubModuleIdJson(long subModuleId)
        {
            var functions = await _systemFunctionService.IdTitlePair(subModuleId);

            return Json(functions);
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Function Kendo Tree For Create Supporter")]
        [ActionFunction("System Function")]
        public async Task<IActionResult> FunctionTree_Read([DataSourceRequest] DataSourceRequest request)
        {
            var languageId = await db.SystemLanguage.AsNoTracking().Where(a => a.Name.Equals(culture)).Select(a => a.Id).SingleAsync();

            var subModules = await (from a in db.SystemSubModule
                                    join b in db.SystemTranslate on a.Name equals b.Key into c
                                    from d in c.DefaultIfEmpty()
                                    where d == null ? true : d.LanguageId.Value.Equals(languageId) && d.Type.Equals((byte)SystemTranslateTypes.ViewsAndContents)
                                    select new CreateSupporterFunctionTreeVM
                                    {
                                        Code = a.Code,
                                        Id = a.Id,
                                        ParentId = 0,
                                        Title = a.Name,
                                        TranslatedTitle = string.IsNullOrEmpty(d.Value) ? "---" : d.Value
                                    }).AsNoTracking().ToListAsync();

            int counter = -1;
            foreach (var item in subModules)
            {
                item.Row = item.Id;
                item.Id = counter;
                counter--;
            }

            var functions = await (from a in db.SystemFunction
                                   join b in db.SystemTranslate on a.Name equals b.Key
                                   where b.LanguageId.Value.Equals(languageId) && b.Type.Equals((byte)SystemTranslateTypes.Function)
                                   select new CreateSupporterFunctionTreeVM
                                   {
                                       Code = a.Code,
                                       Id = a.Id,
                                       ParentId = a.SubModuleId,
                                       Title = a.Name,
                                       TranslatedTitle = string.IsNullOrEmpty(b.Value) ? "---" : b.Value
                                   }).AsNoTracking().ToListAsync();

            foreach (var item in functions)
            {
                var subId = subModules.Single(a => a.Row.Equals(item.ParentId)).Id;
                item.ParentId = subId;
            }

            List<CreateSupporterFunctionTreeVM> data = new();
            data.AddRange(subModules);
            data.AddRange(functions);

            return Json(await data.OrderBy(a => a.ParentId).ThenBy(a => a.Title).ToDataSourceResultAsync(request));
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "System Function Kendo Tree For Edit Supporter")]
        [ActionFunction("System Function")]
        public async Task<IActionResult> FunctionTreeEdit_Read([DataSourceRequest] DataSourceRequest request, string rowId)
        {
            var supporterId = await db.SupportTicketingSupporter.AsNoTracking().Where(a => a.RowId.Equals(rowId)).Select(a => a.Id).FirstAsync();
            var supporterAccessList = await db.SupportTicketingSupporterAccess.AsNoTracking().Where(a => a.SupporterId.Equals(supporterId) && !a.ValidTo.HasValue).Select(a => new { a.SubModuleId, a.FunctionId }).ToListAsync();

            var languageId = await db.SystemLanguage.AsNoTracking().Where(a => a.Name.Equals(culture)).Select(a => a.Id).SingleAsync();

            var subModules = await (from a in db.SystemSubModule
                                    join b in db.SystemTranslate on a.Name equals b.Key into c
                                    from d in c.DefaultIfEmpty()
                                    where d == null ? true : d.LanguageId.Value.Equals(languageId) && d.Type.Equals((byte)SystemTranslateTypes.ViewsAndContents)
                                    select new EditSupporterFunctionTreeVM
                                    {
                                        Code = a.Code,
                                        Id = a.Id,
                                        ParentId = 0,
                                        Title = a.Name,
                                        IsSelected = false,
                                        TranslatedTitle = string.IsNullOrEmpty(d.Value) ? "---" : d.Value
                                    }).AsNoTracking().ToListAsync();

            int counter = -1;
            foreach (var item in subModules.AsParallel())
            {
                item.Row = item.Id;
                item.Id = counter;
                counter--;
            }

            var functions = await (from a in db.SystemFunction
                                   join b in db.SystemTranslate on a.Name equals b.Key
                                   where b.LanguageId.Value.Equals(languageId) && b.Type.Equals((byte)SystemTranslateTypes.Function)
                                   select new EditSupporterFunctionTreeVM
                                   {
                                       Code = a.Code,
                                       Id = a.Id,
                                       ParentId = a.SubModuleId,
                                       Title = a.Name,
                                       Row = a.SubModuleId,
                                       IsSelected = supporterAccessList.Select(a => a.FunctionId).Contains(a.Id),
                                       TranslatedTitle = string.IsNullOrEmpty(b.Value) ? "---" : b.Value
                                   }).AsNoTracking().ToListAsync();

            foreach (var item in functions.AsParallel())
            {
                var subId = subModules.Single(a => a.Row.Equals(item.ParentId)).Id;
                item.ParentId = subId;
            }

            foreach (var item in subModules.AsParallel())
            {
                item.IsSelected = functions.Where(a => a.Row.Equals(item.Row)).Count() == supporterAccessList.Where(a => a.SubModuleId.Equals(item.Row)).Count();
                item.IsSelected = functions.Where(a => a.Row.Equals(item.Row)).Any() && item.IsSelected;
            }

            List<EditSupporterFunctionTreeVM> data = new();
            data.AddRange(subModules);
            data.AddRange(functions);

            return Json(await data.OrderBy(a => a.ParentId).ThenBy(a => a.Title).ToDataSourceResultAsync(request));
        }
    }
}
