using Helpers;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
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

namespace MES.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class SecurityController : BaseController
    {
        private readonly ApplicationDbContext db;
        private readonly IWebHostEnvironment _environment;
        private readonly GenerateViewNotification _notification;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ISystemRoleService _systemRoleService;
        private readonly ISystemRouteService _systemRouteService;
        private readonly ISecurityPermissionFunctionService _securityPermissionFunctionService;
        private readonly IAdvancedSearchService _advancedSearch;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMemoryCache _memoryCache;
        private readonly IExecuteSqlRawAsyncService _executeSqlRawAsyncService;

        public SecurityController(ApplicationDbContext context, IWebHostEnvironment environment, GenerateViewNotification notification, RoleManager<ApplicationRole> roleManager, UserManager<ApplicationUser> userManager, IStringLocalizer<MessageResource> localizer, ISystemRoleService systemRoleService, ISystemRouteService systemRouteService, ISecurityPermissionFunctionService securityPermissionFunctionService, IAdvancedSearchService advancedSearch = null, IUnitOfWork unitOfWork = null, IMemoryCache memoryCache = null, IExecuteSqlRawAsyncService executeSqlRawAsyncService = null)
        {
            db = context;
            _environment = environment;
            _notification = notification;
            _roleManager = roleManager;
            _userManager = userManager;
            _localizer = localizer;
            _systemRoleService = systemRoleService;
            _systemRouteService = systemRouteService;
            _securityPermissionFunctionService = securityPermissionFunctionService;
            _advancedSearch = advancedSearch;
            _unitOfWork = unitOfWork;
            _memoryCache = memoryCache;
            _executeSqlRawAsyncService = executeSqlRawAsyncService;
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
                    if (!await db.SystemSecurityRolePermissions.AnyAsync(a => a.RoleId.Equals(role.Id)))
                    {
                        try
                        {
                            await _securityPermissionFunctionService.CreateDefaultSecurityRolePermission(role.Id);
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
            request = _advancedSearch.ProccessRequest(request, "Id", "desc");
            var data = await _systemRouteService.GetAll(request, _advancedSearch.MakeQuery(request.Input, "SystemSecurityRoutes"));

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
                    await _unitOfWork.CommitAsync();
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

        //[ActionType(SystemRouteTypes.Other)]
        //[Display(Name = "Role Permission Tree Data")]
        //[ActionFunction("System Role Permission")]
        //public async Task<IActionResult> RolePermission_Tree(string userId, long? itemId, int? level, string cacheId)
        //{
        //    if (_memoryCache.TryGetValue($"searchData-{cacheId}", out TreeSearchDataModel searchData))
        //    {
        //        return UserPermission_Search(searchData);
        //    }
        //    else
        //    {
        //        if (!_memoryCache.TryGetValue(cacheId, out List<SystemSecurityUserPermissionTreeViewModel> data))
        //        {
        //            data = await _userPermissionService.GetTreeByUserId(userId);
        //            _memoryCache.Set(cacheId, data, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
        //        }

        //        if (level.HasValue)
        //        {
        //            data = data.GetTreeByLevel(level.Value).ToList();
        //            _memoryCache.Set(cacheId, data, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
        //        }
        //        else if (itemId.HasValue)
        //        {
        //            data = data.GetTreeByParentId(itemId.Value).ToList();
        //            _memoryCache.Set(cacheId, data, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) });
        //        }


        //        ViewData["Level"] = level;

        //        return PartialView("_UserPermission", data.Where(a => a.IsVisible).OrderBy(a => a.TreeId));
        //    }
        //}

        //public async Task<IActionResult> RolePermission_Read([DataSourceRequest] DataSourceRequest request, string roleId)
        //{
        //    var data = await db.SystemSecurityRolePermissions.Include(a => a.Types_RolePermissionId).Include(a => a.SystemModule).Include(a => a.SystemSubModule).Include(a => a.SystemFunction)
        //        .Where(a => a.RoleId.Equals(roleId))
        //        .Select(a => new CreateSecurityPermissionTreeVM
        //        {
        //            Id = a.Id,
        //            Type = a.ModuleId.HasValue ? (byte)PermissionVMRelationType.Module : a.SubModuleId.HasValue ? (byte)PermissionVMRelationType.Submodule : a.FunctionId.HasValue ? (byte)PermissionVMRelationType.Function : byte.MaxValue,
        //            ItemId = a.ModuleId.HasValue ? a.ModuleId.Value : a.SubModuleId.HasValue ? a.SubModuleId.Value : a.FunctionId.HasValue ? a.FunctionId.Value : 0,
        //            ParentId = a.ParentId,
        //            PermissionTypes = string.Join(',', a.Types_RolePermissionId.Select(a => a.Type)),
        //            expanded = !a.Types_RolePermissionId.Any(a => a.Type.Equals((byte)SystemPermissionTypes.Deny)),
        //            Title = a.ModuleId.HasValue ? a.SystemModule.Name : a.SubModuleId.HasValue ? a.SystemSubModule.Name : a.FunctionId.HasValue ? a.SystemFunction.Name : ""
        //        }).ToTreeDataSourceResultAsync(request,
        //            e => e.Id,
        //            e => e.ParentId,
        //            e => e
        //        );

        //    if (data == null)
        //        return NotFound();

        //    return Json(data);
        //}

        //[HttpPost]
        //[ActionType(SystemRouteTypes.PostUpdate)]
        //[Display(Name = "Save Role Permission")]
        //public async Task<IActionResult> SaveRolePermission(string RoleId)
        //{
        //    var inputData = Request.Form.Where(a => a.Key.Contains("item"));
        //    if (!inputData.Any())
        //    {
        //        TempData.Put("Notification", _notification.GlobalSuccess());
        //        return RedirectToAction(nameof(RolePermission), new { id = RoleId });
        //    }


        //    var idList = new List<long>();
        //    foreach (var item in inputData)
        //    {
        //        long id = Convert.ToInt64(item.Key.Replace("item[", "").Replace("]", ""));
        //        idList.Add(id);
        //    }

        //    var data = await db.SystemSecurityRolePermissions.Include(a => a.Types_RolePermissionId).Where(a => a.RoleId.Equals(RoleId) && idList.Contains(a.Id)).ToListAsync();

        //    foreach (var item in inputData)
        //    {
        //        long id = Convert.ToInt64(item.Key.Replace("item[", "").Replace("]", ""));

        //        string permissionsStr = item.Value;

        //        var dataItem = data.Single(a => a.Id.Equals(id));
        //        var permissions = permissionsStr.Split(',');

        //        if (dataItem.Types_RolePermissionId != null)
        //            db.RemoveRange(dataItem.Types_RolePermissionId.AsEnumerable());

        //        foreach (var p in permissions)
        //        {
        //            db.Add(new SystemSecurityRolePermissionType
        //            {
        //                Type = (SystemPermissionTypes)Convert.ToInt32(p),
        //                RolePermissionId = id
        //            });
        //        }
        //    }

        //    db.UpdateRange(data.AsEnumerable());

        //    try
        //    {
        //        await db.SaveChangesAsync();

        //        await Functions.UpdateRolePermissionTypeForUserPermission(RoleId, data, db);

        //        TempData.Put("Notification", _notification.GlobalSuccess());
        //        return RedirectToAction(nameof(RolePermission), new { id = RoleId });
        //    }
        //    catch (Exception e)
        //    {
        //        TempData.Put("Notification", _notification.GlobalException(e));
        //    }

        //    return Redirect(Request.Headers["Referer"].ToString());
        //}
        #endregion
    }
}
