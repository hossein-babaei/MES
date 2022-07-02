using Helpers;
using MES.Domain.Models;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Mvc.Helpers;
using MES.Application.ViewModels.System;
using MES.Application.Web.Extensions;
using MES.Application.Interfaces;
using MES.Application.Interfaces.System;
using MES.Application.Library.StaticContents;
using Microsoft.AspNetCore.Authorization;
using X.PagedList;
using MES.Domain.Base.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using MES.Application.Library.Models;
using MES.Application.Library.Extensions;
using System.Linq.Expressions;
using System.Linq.Dynamic.Core;
using MES.Application.Library.PresentationNotifier;
using Microsoft.AspNetCore.SignalR;
using MES.Hubs;
using MES.Application.Library.GlobalSearch;

namespace MES.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class SecurityController : BaseController
    {
        private readonly GenerateViewNotification _notification;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ISystemRoleService _systemRoleService;
        private readonly ISystemRouteService _systemRouteService;
        private readonly ISecurityPermissionFunctionService _securityPermissionFunctionService;
        private readonly IMemoryCache _memoryCache;
        private readonly IExecuteSqlRawAsyncService _executeSqlRawAsyncService;
        private readonly ISystemSecurityRolePermissionService _systemSecurityRolePermissionService;
        private readonly ISystemSecurityRolePermissionTypeService _systemSecurityRolePermissionTypeService;
        private readonly IGlobalSearchService _globalSearchService;

        public SecurityController(IHubContext<SystemHub> systemHub, GenerateViewNotification notification, RoleManager<ApplicationRole> roleManager, UserManager<ApplicationUser> userManager, IStringLocalizer<MessageResource> localizer, ISystemRoleService systemRoleService, ISystemRouteService systemRouteService, ISecurityPermissionFunctionService securityPermissionFunctionService, IUnitOfWork unitOfWork = null, IMemoryCache memoryCache = null, IExecuteSqlRawAsyncService executeSqlRawAsyncService = null, ISystemSecurityRolePermissionService systemSecurityRolePermissionService = null, ISystemSecurityRolePermissionTypeService systemSecurityRolePermissionTypeService = null, IGlobalSearchService globalSearchService = null)
        : base(unitOfWork, systemHub, localizer)
        {
            _notification = notification;
            _roleManager = roleManager;
            _userManager = userManager;
            _systemRoleService = systemRoleService;
            _systemRouteService = systemRouteService;
            _securityPermissionFunctionService = securityPermissionFunctionService;
            _memoryCache = memoryCache;
            _executeSqlRawAsyncService = executeSqlRawAsyncService;
            _systemSecurityRolePermissionService = systemSecurityRolePermissionService;
            _systemSecurityRolePermissionTypeService = systemSecurityRolePermissionTypeService;
            _globalSearchService = globalSearchService;
        }

        public IActionResult Index()
        {
            return View();
        }

        #region Roles
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Roles")]
        [ActionFunction("System Role")]
        public async Task<IActionResult> Roles()
        {
            var data = await _roleManager.Roles.AsNoTracking().Select(a => new RoleManagementViewModel
            {
                Id = a.Id,
                Name = a.Name
            }).OrderBy(a => a.Name).ToListAsync();

            return View(data);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Role")]
        [ActionFunction("System Role", "RoleManagementViewModel")]
        public async Task<IActionResult> CreateRole(RoleManagementViewModel r)
        {
            if (ModelState.IsValid)
            {
                var role = new ApplicationRole { Name = r.Name };
                var result = await _roleManager.CreateAsync(role);

                if (result.Succeeded)
                {
                    try
                    {
                        await _securityPermissionFunctionService.CreateDefaultSecurityRolePermission(role.Id);
                        await _executeSqlRawAsyncService.CreateSecurityRolePermissionTreeId();
                    }
                    catch (Exception e)
                    {
                        TempData.Put("Notification", _notification.GlobalException(e));
                        return Redirect(Request.Headers["Referer"].ToString());
                    }

                    TempData.Put("Notification", _notification.GlobalSuccess());
                }
                else
                {
                    string err = "";
                    foreach (var item in result.Errors)
                    {
                        if (item.Equals(result.Errors.Last()))
                            err += $"{item.Code} - {item.Description}";
                        else
                            err += $"{item.Code} - {item.Description} | ";
                    }
                    TempData.Put("Notification", _notification.CustomError(err));
                }
            }
            else
                TempData.Put("Notification", _notification.GlobalFormInvalid());

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Role Edit Form")]
        [ActionFunction("System Role")]
        public async Task<IActionResult> EditRole(string id)
        {
            return PartialView("~/Views/Security/Edit/Role.cshtml", await _roleManager.Roles.AsNoTracking().Select(a => new RoleManagementViewModel
            {
                Id = a.Id,
                Name = a.Name
            }).FirstOrDefaultAsync(a => a.Id.Equals(id)));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Role")]
        [ActionFunction("System Role", "RoleManagementViewModel")]
        public async Task<IActionResult> EditRole(RoleManagementViewModel r)
        {
            if (ModelState.IsValid)
            {
                var role = await _roleManager.FindByIdAsync(r.Id);

                role.Name = r.Name;

                var result = await _roleManager.UpdateAsync(role);

                if (result.Succeeded)
                {
                    if (!await _systemSecurityRolePermissionService.Any(role.Id))
                    {
                        try
                        {
                            await _securityPermissionFunctionService.CreateDefaultSecurityRolePermission(role.Id);
                            await _executeSqlRawAsyncService.CreateSecurityRolePermissionTreeId();
                        }
                        catch (Exception e)
                        {
                            TempData.Put("Notification", _notification.GlobalException(e));
                            return Redirect(Request.Headers["Referer"].ToString());
                        }
                    }

                    TempData.Put("Notification", _notification.GlobalSuccess());
                }
                else
                {
                    string err = "";
                    foreach (var item in result.Errors)
                    {
                        if (item.Equals(result.Errors.Last()))
                            err += $"{item.Code} - {item.Description}";
                        else
                            err += $"{item.Code} - {item.Description} | ";
                    }
                    TempData.Put("Notification", _notification.CustomError(err));
                }
            }
            else
                TempData.Put("Notification", _notification.GlobalFormInvalid());

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Get Users In Specific Role")]
        [ActionFunction("System Role")]
        public async Task<IActionResult> GetUsersInRole(string id, int? p)
        {
            var role = await _roleManager.FindByIdAsync(id);
            ViewData["RoleInfo"] = role;

            ViewData["Data"] = await _systemRoleService.UsersInRole(role.Name, p ?? 1, PagedListDefaults.GetPageSize());

            return PartialView("~/Views/Security/_UsersInRole.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Remove User From Specific Role")]
        [ActionFunction("System Role")]
        public async Task<IActionResult> RemoveFromRole(string roleId, string userId)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            var user = await _userManager.FindByIdAsync(userId);

            var result = await _userManager.RemoveFromRoleAsync(user, role.Name);
            if (result.Succeeded)
                TempData.Put("Notification", _notification.GlobalSuccess());
            else
            {
                string err = "";
                foreach (var item in result.Errors)
                {
                    if (item.Equals(result.Errors.Last()))
                        err += $"{item.Code} - {item.Description}";
                    else
                        err += $"{item.Code} - {item.Description} | ";
                }
                TempData.Put("Notification", _notification.CustomError(err));
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        #region SecurityRoute
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Security Route List")]
        [ActionFunction("System Security Route")]
        public async Task<IActionResult> SecurityRoute(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _systemRouteService.GetAll(pageNum, pageSize);
            return View();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Security Route List Search")]
        [ActionFunction("System Security Route", "PagedListRequestModel")]
        public async Task<IActionResult> SecurityRoute_Search(PagedListRequestModel request)
        {
            var data = await _systemRouteService.GetAll(request);

            ViewData["Data"] = data;
            return View();
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Security Route")]
        [ActionFunction("System Security Route")]
        public async Task<IActionResult> EditSecurityRoute(string id)
        {
            return PartialView("~/Views/Security/Edit/SecurityRoute.cshtml", await _systemRouteService.Find(id));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Security Route")]
        [ActionFunction("System Security Route", "SystemRoute")]
        public async Task<IActionResult> EditSecurityRoute(SystemRouteViewModel s)
        {
            if (ModelState.IsValid)
            {
                var result = TranslateMessage(await _systemRouteService.Update(s));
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
        #endregion

        #region RolePermission
        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Role Permission")]
        [ActionFunction("System Role Permission")]
        public IActionResult RolePermission(string id)
        {
            ViewData["RoleId"] = id;
            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Role Permission Tree Data")]
        [ActionFunction("System Role Permission")]
        public async Task<IActionResult> RolePermission_Tree(string roleId, long? itemId, int? level, string cacheId)
        {
            if (_memoryCache.TryGetValue($"searchData-{cacheId}", out PagedListRequestModel searchData))
            {
                return RolePermission_Search(searchData);
            }
            else
            {
                if (!_memoryCache.TryGetValue(cacheId, out List<SecurityRolePermissionTreeViewModel> data))
                {
                    data = await _systemSecurityRolePermissionService.GetRolePermissionsForBuildSecurityTree(roleId);
                    _memoryCache.Set(cacheId, data, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
                }

                if (level.HasValue)
                {
                    data = data.GetTreeByLevel(level.Value).ToList();
                    _memoryCache.Set(cacheId, data, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
                }
                else if (itemId.HasValue)
                {
                    data = data.GetTreeByParentId(itemId.Value).ToList();
                    _memoryCache.Set(cacheId, data, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
                }


                ViewData["Level"] = level;

                return PartialView("_RolePermission", data.Where(a => a.IsVisible).OrderBy(a => a.TreeId));
            }
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Search In Role Permission Tree Cache")]
        [ActionFunction("System Role Permission", "TreeSearchDataModel")]
        public IActionResult RolePermission_Search(PagedListRequestModel request)
        {
            if (string.IsNullOrEmpty(request.CacheId))
                return BadRequest();

            var searchData = (List<SecurityRolePermissionTreeViewModel>)_memoryCache.Get(request.CacheId);
            List<SecurityRolePermissionTreeViewModel> searchData1 = searchData.Select(o => o.ShallowCopy()).ToList();

            var param0 = Expression.Parameter(typeof(SystemPermissionTypes));
            List<(string EnumName, int Index)> enumList = new()
            {
                new("SystemPermissionTypes", 0)
            };

            var searchIds = searchData1.AsQueryable().Where(_globalSearchService.MakeExpression<SecurityRolePermissionTreeViewModel>(request, nameof(SecurityRolePermissionTreeViewModel.Id), "desc")).Select(o => o.Id).ToList();
            /*searchData1.AsQueryable().Where(_advancedSearch.MakeWhereCondition(request.Input, "SecurityRolePermissionTreeViewModel", enumList), param0).Select(o => o.Id).ToList();*/
            searchData1 = searchData1.GetSearchTree(searchIds).ToList();

            var cacheOption = new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) };
            _memoryCache.Set($"searchData-{request.CacheId}", request, cacheOption);

            ViewData["Request"] = request;
            return PartialView("_RolePermission", searchData1.Where(a => a.IsVisible).OrderBy(a => a.TreeId).ToList());
        }

        [HttpDelete]
        public IActionResult Role_Search(string cacheId)
        {
            _memoryCache.Remove($"searchData-{cacheId}");

            return PartialView("_RolePermission", _memoryCache.Get<List<SecurityRolePermissionTreeViewModel>>(cacheId).Where(a => a.IsVisible).OrderBy(a => a.TreeId));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Change Role Permission In Tree Cache")]
        [ActionFunction("System Role Permission")]
        public IActionResult ChangeRolePermission(long id, List<SystemPermissionTypes> values, string cacheId)
        {
            //if cache is empty, user must be refresh the page
            if (!_memoryCache.TryGetValue(cacheId, out List<SecurityRolePermissionTreeViewModel> data))
                return NotFound();

            var items = data.GetChilds(id).Select(a => a.Id);
            foreach (var item in data.Where(a => items.Contains(a.Id)))
            {
                if (item.HasChild)
                    item.IsExpanded = true;

                item.IsVisible = true;
                item.IsChanged = true;
                item.PermissionTypes = values;
            }

            return PartialView("_RolePermission", data.Where(a => a.IsVisible).OrderBy(a => a.TreeId));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Save Role Permission From Tree Cache")]
        [ActionFunction("System Role Permission")]
        public async Task<IActionResult> SaveRolePermissionChanges(string cacheId)
        {
            if (!_memoryCache.TryGetValue(cacheId, out List<SecurityRolePermissionTreeViewModel> data))
                return NotFound();

            var changedItems = data.Where(a => a.IsChanged).ToList();
            var result = await _systemSecurityRolePermissionTypeService.EditRolePermissions(changedItems);

            if (!result.Any(a => a.Type.Equals(ViewNotificationTypes.error)))
            {
                try
                {
                    await SaveChanges();

                    result.Add(new PresentationNotifierModel
                    {
                        Description = _localizer[Application.Library.Messages.SuccessMessage.OperationSuccess],
                        Title = _localizer["Success"],
                        Type = ViewNotificationTypes.success
                    });
                }
                catch (Exception ex)
                {
                    result.Add(new PresentationNotifierModel
                    {
                        Description = _localizer[ex.Message],
                        Title = _localizer["Exception"],
                        Type = ViewNotificationTypes.error
                    });
                }
            }

            TempData.Put("NotificationList", result);
            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion
    }
}
