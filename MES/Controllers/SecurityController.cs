using Helpers;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MES.Attributes;
using MES.Data;
using MES.Models;
using Microsoft.AspNetCore.Authorization;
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

namespace MES.Controllers
{
    public class SecurityController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IWebHostEnvironment _environment;
        private readonly GenerateViewNotification _notification;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<MessageResource> _localizer;

        public SecurityController(ApplicationDbContext context, IWebHostEnvironment environment, GenerateViewNotification notification, RoleManager<ApplicationRole> roleManager, UserManager<ApplicationUser> userManager, IStringLocalizer<MessageResource> localizer)
        {
            db = context;
            _environment = environment;
            _notification = notification;
            _roleManager = roleManager;
            _userManager = userManager;
            _localizer = localizer;
        }

        public IActionResult Index()
        {
            return View();
        }

        #region Users
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "User List")]
        public IActionResult Users()
        {
            ViewData["DefaultPassword"] = ConfigurationManager.AppSetting["Config:DefaultPassword"];
            return View();
        }

        public async Task<IActionResult> Users_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(await _userManager.Users.AsNoTracking().OrderByDescending(a => a.RegisterDate).ToDataSourceResultAsync(request));
        }

        [HttpGet]
        [Display(Name = "Create User")]
        public async Task<IActionResult> CreateUser()
        {
            ViewData["Roles"] = await _roleManager.Roles.OrderBy(a => a.Name).ToListAsync();
            return PartialView("~/Views/Security/Create/User.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create User")]
        public async Task<IActionResult> CreateUser(CreateUserVM input)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var user = new ApplicationUser
            {
                Firstname = input.Firstname,
                Lastname = input.Lastname,
                UserName = input.Username,
                RegisterDate = DateTime.Now
            };

            if (!string.IsNullOrWhiteSpace(input.Email))
            {
                user.Email = input.Email;
                user.EmailConfirmed = true;
            }

            if (!string.IsNullOrWhiteSpace(input.PhoneNumber))
            {
                user.PhoneNumber = input.PhoneNumber;
                user.PhoneNumberConfirmed = true;
            }

            if (input.Avatar != null)
            {
                var validTypes = new string[] { "image/jpeg", "image/png" };
                if (validTypes.Contains(input.Avatar.ContentType))
                {
                    var fileName = Path.GetRandomFileName() + Path.GetExtension(input.Avatar.FileName).ToLower();
                    using (var stream = new FileStream(Path.Combine(_environment.WebRootPath, "img\\avatar", fileName), FileMode.Create))
                    {
                        await input.Avatar.CopyToAsync(stream);
                    }
                    user.Avatar = fileName;
                }
                else
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["This image type is not allowed. |danger"].ToString()));
                    return Redirect(Request.Headers["Referer"].ToString());
                }
            }

            var createResult = await _userManager.CreateAsync(user, string.IsNullOrWhiteSpace(input.Password) ? ConfigurationManager.AppSetting["Config:DefaultPassword"] : input.Password);
            if (createResult.Succeeded)
            {
                bool isRoleSucceed = true;
                foreach (var role in input.RoleName)
                {
                    var addToRoleResult = await _userManager.AddToRoleAsync(user, role);
                    if (!addToRoleResult.Succeeded)
                        isRoleSucceed = false;
                }
                if (isRoleSucceed)
                {
                    TempData.Put("Notification", _notification.GlobalSuccess());

                    try
                    {
                        await CreateDefaultSecurityUserPermission(user.Id);
                    }
                    catch (Exception e)
                    {
                        TempData.Put("Notification", _notification.GlobalException(e));
                        return Redirect(Request.Headers["Referer"].ToString());
                    }
                }
                else
                    TempData.Put("Notification", _notification.CustomError(_localizer["The user was successfully registered but an error occurred while assigning the role to the user."].ToString()));
            }
            else
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["New user registration encountered an error."].ToString()));
                if (createResult.Errors.Any())
                {
                    List<string> errorList = new();

                    foreach (var err in createResult.Errors)
                    {
                        errorList.Add($"Code: {err.Code} | {err.Description}");
                    }
                    TempData.Put("Notification", _notification.CustomErrorList(errorList));
                }
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit User")]
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            return View("~/Views/Security/Edit/User.cshtml", new EditUserVM
            {
                Avatar = user.Avatar,
                Email = user.Email,
                EmailConfirmed = user.EmailConfirmed,
                Firstname = user.Firstname,
                Id = user.Id,
                Lastname = user.Lastname,
                LockoutEnabled = user.LockoutEnabled,
                LockoutEnd = user.LockoutEnd,
                PhoneNumber = user.PhoneNumber,
                PhoneNumberConfirmed = user.PhoneNumberConfirmed
            });
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit User")]
        public async Task<IActionResult> EditUser(EditUserVM u, IFormFile pic)
        {
            if (ModelState.IsValid)
            {
                u.PhoneNumber = u.PhoneNumber.PersianToEnglish();
                if (!u.PhoneNumber.isNumber())
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["The entered mobile number must be a number."].ToString()));
                    return Redirect(Request.Headers["Referer"].ToString());
                }
                if (await _userManager.Users.AnyAsync(a => a.PhoneNumber.Equals(u.PhoneNumber) && !a.Id.Equals(u.Id)))
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["The mobile number entered in the system is registered."].ToString()));
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                var user = await _userManager.FindByIdAsync(u.Id);

                user.Firstname = u.Firstname;
                user.Lastname = u.Lastname;
                user.Email = u.Email;
                user.EmailConfirmed = u.EmailConfirmed;
                user.PhoneNumber = u.PhoneNumber;
                user.PhoneNumberConfirmed = u.PhoneNumberConfirmed;

                var validTypes = new string[] { "image/jpeg", "image/png" };
                if (pic != null)
                {
                    if (validTypes.Contains(pic.ContentType))
                    {
                        var fileName = Path.GetRandomFileName() + Path.GetExtension(pic.FileName).ToLower();
                        using (var stream = new FileStream(Path.Combine(_environment.WebRootPath, "img\\avatar", fileName), FileMode.Create))
                        {
                            await pic.CopyToAsync(stream);
                        }
                        if (!string.IsNullOrEmpty(user.Avatar))
                        {
                            try
                            {
                                System.IO.File.Delete(Path.Combine(_environment.WebRootPath, "img\\avatar", user.Avatar));
                            }
                            catch (Exception e)
                            {
                                TempData.Put("Notification", _notification.GlobalException(e));
                                return Redirect(Request.Headers["Referer"].ToString());
                            }
                        }
                        user.Avatar = fileName;
                    }
                    else
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["This image type is not allowed. |danger"].ToString()));
                        return Redirect(Request.Headers["Referer"].ToString());
                    }
                }

                var update = await _userManager.UpdateAsync(user);
                if (update.Succeeded)
                {
                    TempData.Put("Notification", _notification.GlobalSuccess());

                    if (!await db.SystemSecurityUserPermissions.AnyAsync(a => a.UserId.Equals(user.Id)))
                    {
                        try
                        {
                            await CreateDefaultSecurityUserPermission(user.Id);
                        }
                        catch (Exception e)
                        {
                            TempData.Put("Notification", _notification.GlobalException(e));
                            return Redirect(Request.Headers["Referer"].ToString());
                        }
                    }

                    return RedirectToAction(nameof(Users));
                }
                else
                {
                    string error = "";
                    foreach (var item in update.Errors)
                    {
                        if (item.Equals(update.Errors.Last()))
                        {
                            error = error + item.Code + " " + item.Description;
                        }
                        else
                        {
                            error = error + item.Code + " " + item.Description + " | ";
                        }
                    }
                    TempData.Put("Notification", _notification.CustomError(_localizer["The operation was not successful. Details: {0} |danger", error].ToString()));
                }
            }
            else
                TempData.Put("Notification", _notification.GlobalFormInvalid());

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Edit User Role (Ajax)")]
        public async Task<JsonResult> EditUserRole(string userId, string roleName, bool Value)
        {
            var appUser = await _userManager.FindByIdAsync(userId);
            if (Value)
            {
                var result = await _userManager.AddToRoleAsync(appUser, roleName);
                if (result.Succeeded)
                    return Json(true);
                else
                    return Json(false);

            }
            else
            {
                var result = await _userManager.RemoveFromRoleAsync(appUser, roleName);
                if (result.Succeeded)
                    return Json(true);
                else
                    return Json(false);
            }
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "User Lock (Ajax)")]
        public async Task<IActionResult> UserLock(string id, string note)
        {
            if (!string.IsNullOrEmpty(id))
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user != null)
                {
                    if (!string.IsNullOrWhiteSpace(note))
                    {
                        user.LockoutReason = note;
                        var updateResult = await _userManager.UpdateAsync(user);
                        if (!updateResult.Succeeded)
                        {
                            TempData.Put("Notification", _notification.CustomError(_localizer["The operation was not successful. Error in note update."].ToString()));
                            return Redirect(Request.Headers["Referer"].ToString());
                        }
                    }
                    await _userManager.SetLockoutEnabledAsync(user, true);
                    var result = await _userManager.SetLockoutEndDateAsync(user, DateTime.Now.AddYears(10));
                    if (result.Succeeded)
                        TempData.Put("Notification", _notification.GlobalSuccess());
                    else
                        TempData.Put("Notification", _notification.CustomError(_localizer["The operation was not successful."].ToString()));
                }
                else
                    TempData.Put("Notification", _notification.CustomError(_localizer["The user not found."].ToString()));
            }
            else
                TempData.Put("Notification", _notification.CustomError(_localizer["The request not valid."].ToString()));

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "User Unlock (Ajax)")]
        public async Task<IActionResult> UserUnlock(string id)
        {
            if (!string.IsNullOrEmpty(id))
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user != null)
                {
                    user.LockoutReason = "";
                    var updateResult = await _userManager.UpdateAsync(user);
                    if (!updateResult.Succeeded)
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["The operation was not successful. Error in note update."].ToString()));
                        return Redirect(Request.Headers["Referer"].ToString());
                    }
                    var result = await _userManager.SetLockoutEndDateAsync(user, null);
                    if (result.Succeeded)
                        TempData.Put("Notification", _notification.GlobalSuccess());
                    else
                        TempData.Put("Notification", _notification.CustomError(_localizer["The operation was not successful."].ToString()));
                }
                else
                    TempData.Put("Notification", _notification.CustomError(_localizer["The user not found."].ToString()));
            }
            else
                TempData.Put("Notification", _notification.CustomError(_localizer["The request not valid."].ToString()));

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Reset Password (Ajax)")]
        public async Task<IActionResult> ResetPassword(string id)
        {
            var userInfo = await _userManager.FindByIdAsync(id);
            var removePasswordResult = await _userManager.RemovePasswordAsync(userInfo);
            if (removePasswordResult.Succeeded)
            {
                var addPasswordResult = await _userManager.AddPasswordAsync(userInfo, ConfigurationManager.AppSetting["Config:DefaultPassword"]);
                if (addPasswordResult.Succeeded)
                    return Json(new { msg = _localizer["The opration was successful."].ToString(), status = "success" });
            }

            return Json(new { msg = _localizer["The opration was not successful."].ToString(), status = "error" });
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Get User Role")]
        public async Task<IActionResult> GetUserRoles(string id)
        {
            ViewData["UserInfo"] = await _userManager.FindByIdAsync(id);
            return PartialView("~/Views/Security/_GetUserRoles.cshtml");
        }

        public async Task<IActionResult> GetUserRoles_Read([DataSourceRequest] DataSourceRequest request, string userId)
        {
            var currenRoles = await db.UserRoles.AsNoTracking().Where(a => a.UserId.Equals(userId)).Select(a => a.RoleId).ToListAsync();
            var data = _roleManager.Roles.AsNoTracking().Select(a => new RoleVM 
            { 
                Id = a.Id,
                Name = a.Name, 
                Selected = currenRoles.Contains(a.Id) 
            });
            return Json(await data.ToDataSourceResultAsync(request));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Change User Role")]
        public async Task<IActionResult> ChangeUserRole(string userId, string roleId, bool value)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var role = await _roleManager.FindByIdAsync(roleId);

            IdentityResult result;
            if (value)
                result = await _userManager.AddToRoleAsync(user, role.Name);
            else
                result = await _userManager.RemoveFromRoleAsync(user, role.Name);

            if (result.Succeeded)
            {
                await HttpContext.RefreshLoginAsync();
                return Json(new { msg = _localizer["The operation was successful."].ToString(), status = "success" });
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
                return Json(new { msg = err, status = "error" });
            }
        }
        #endregion

        #region Roles
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Roles")]
        public async Task<IActionResult> Roles()
        {
            var data = await _roleManager.Roles.AsNoTracking().Select(a => new RoleVM
            {
                Id = a.Id,
                Name = a.Name
            }).ToListAsync();

            return View(data);
        }

        public async Task<IActionResult> Roles_Read([DataSourceRequest] DataSourceRequest request)
        {
            var data = await _roleManager.Roles.AsNoTracking().Select(a => new RoleVM
            {
                Id = a.Id,
                Name = a.Name
            }).OrderBy(a => a.Name).ToDataSourceResultAsync(request);
            return Json(data);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Role")]
        public async Task<IActionResult> CreateRole(RoleVM r)
        {
            if (ModelState.IsValid)
            {
                var role = new ApplicationRole { Name = r.Name };
                var result = await _roleManager.CreateAsync(role);

                if (result.Succeeded)
                {
                    try
                    {
                        await CreateDefaultSecurityRolePermission(role.Id);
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
        public async Task<IActionResult> EditRole(string id)
        {
            return PartialView("~/Views/Security/Edit/Role.cshtml", await _roleManager.Roles.AsNoTracking().Select(a => new RoleVM
            {
                Id = a.Id,
                Name = a.Name
            }).FirstOrDefaultAsync(a => a.Id.Equals(id)));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Role")]
        public async Task<IActionResult> EditRole(RoleVM r)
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
                            await CreateDefaultSecurityRolePermission(role.Id);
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
        public async Task<IActionResult> GetUsersInRole(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            ViewData["RoleInfo"] = role;

            return PartialView("~/Views/Security/_UsersInRole.cshtml");
        }

        public async Task<IActionResult> GetUsersInRole_Read([DataSourceRequest] DataSourceRequest request, string roleName)
        {
            var data = from a in db.UserRoles
                       join b in db.ApplicationRole on a.RoleId equals b.Id
                       join c in db.ApplicationUser on a.UserId equals c.Id
                       where b.Name.Equals(roleName)
                       select new UsersInRoleVM { Id = c.Id, Fullname = c.Firstname + " " + c.Lastname };

            return Json(await data.ToDataSourceResultAsync(request));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Remove User From Specific Role")]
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
        public IActionResult SecurityRoute()
        {
            return View();
        }

        public async Task<IActionResult> SecurityRoute_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(await db.SystemSecurityRoutes.Include(a => a.SystemFunction).AsNoTracking().Select(a => new SecurityRouteDataGridVM
            {
                ActionName = a.ActionName,
                ControllerName = a.ControllerName,
                DisplayName = a.DisplayName,
                QueryString = string.IsNullOrWhiteSpace(a.QueryString) ? "---" : a.QueryString,
                RelatedFunctionTitle = a.FunctionId.HasValue ? $"{a.SystemFunction.Name} - {a.SystemFunction.Code}" : "---",
                RowId = a.RowId,
                Type = a.Type
            }).OrderBy(a => a.DisplayName).ToDataSourceResultAsync(request));
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Security Route")]
        public async Task<IActionResult> EditSecurityRoute(string id)
        {
            return PartialView("~/Views/Security/Edit/SecurityRoute.cshtml", await db.SystemSecurityRoutes.AsNoTracking().FirstAsync(a => a.RowId.Equals(id)));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Security Route")]
        public async Task<IActionResult> EditSecurityRoute(SystemSecurityRoute s)
        {
            if (ModelState.IsValid)
            {
                var item = await db.SystemSecurityRoutes.SingleOrDefaultAsync(a => a.RowId.Equals(s.RowId));
                if (item == null)
                    return NotFound();

                item.QueryString = s.QueryString;
                item.Type = s.Type;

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
        #endregion

        #region UserPermission
        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "User Permission")]
        public IActionResult UserPermission(string id)
        {
            ViewData["UserId"] = id;
            return View();
        }

        public async Task<IActionResult> UserPermission_Read([DataSourceRequest] DataSourceRequest request, string userId)
        {
            var data = await db.SystemSecurityUserPermissions.Include(a => a.SystemModule).Include(a => a.SystemSubModule).Include(a => a.SystemFunction)
                .Where(a => a.UserId.Equals(userId))
                .Select(a => new CreateSecurityUserPermissionTreeVM
                {
                    Id = a.Id,
                    Type = a.ModuleId.HasValue ? (byte)PermissionVMRelationType.Module : a.SubModuleId.HasValue ? (byte)PermissionVMRelationType.Submodule : a.FunctionId.HasValue ? (byte)PermissionVMRelationType.Function : byte.MaxValue,
                    ItemId = a.ModuleId.HasValue ? a.ModuleId.Value : a.SubModuleId.HasValue ? a.SubModuleId.Value : a.FunctionId.HasValue ? a.FunctionId.Value : 0,
                    ParentId = a.ParentId,
                    PermissionTypes = a.PermissionType,
                    RolePermissionType = a.RolePermissionType,
                    Title = a.ModuleId.HasValue ? a.SystemModule.Name : a.SubModuleId.HasValue ? a.SystemSubModule.Name : a.FunctionId.HasValue ? a.SystemFunction.Name : ""
                }).ToTreeDataSourceResultAsync(request,
                    e => e.Id,
                    e => e.ParentId,
                    e => e
                );

            if (data == null)
                return NotFound();

            return Json(data);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save User Permission")]
        public async Task<IActionResult> SaveUserPermission(string UserId)
        {
            var inputData = Request.Form.Where(a => a.Key.Contains("item"));
            if (!inputData.Any())
            {
                TempData.Put("Notification", _notification.GlobalSuccess());
                return RedirectToAction(nameof(UserPermission), new { id = UserId });
            }

            var data = await db.SystemSecurityUserPermissions.Where(a => a.UserId.Equals(UserId)).ToListAsync();

            foreach (var item in inputData)
            {
                long id = Convert.ToInt64(item.Key.Replace("item[", "").Replace("]", ""));

                string permissions = item.Value;

                var dataItem = data.Single(a => a.Id.Equals(id));
                dataItem.PermissionType = permissions;
            }

            db.UpdateRange(data.AsEnumerable());

            try
            {
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
                return RedirectToAction(nameof(UserPermission), new { id = UserId });
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        #region RolePermission
        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Role Permission")]
        public IActionResult RolePermission(string id)
        {
            ViewData["RoleId"] = id;
            return View();
        }

        public async Task<IActionResult> RolePermission_Read([DataSourceRequest] DataSourceRequest request, string roleId)
        {
            var data = await db.SystemSecurityRolePermissions.Include(a => a.SystemModule).Include(a => a.SystemSubModule).Include(a => a.SystemFunction)
                .Where(a => a.RoleId.Equals(roleId))
                .Select(a => new CreateSecurityPermissionTreeVM
                {
                    Id = a.Id,
                    Type = a.ModuleId.HasValue ? (byte)PermissionVMRelationType.Module : a.SubModuleId.HasValue ? (byte)PermissionVMRelationType.Submodule : a.FunctionId.HasValue ? (byte)PermissionVMRelationType.Function : byte.MaxValue,
                    ItemId = a.ModuleId.HasValue ? a.ModuleId.Value : a.SubModuleId.HasValue ? a.SubModuleId.Value : a.FunctionId.HasValue ? a.FunctionId.Value : 0,
                    ParentId = a.ParentId,
                    PermissionTypes = a.PermissionType,
                    Title = a.ModuleId.HasValue ? a.SystemModule.Name : a.SubModuleId.HasValue ? a.SystemSubModule.Name : a.FunctionId.HasValue ? a.SystemFunction.Name : ""
                }).ToTreeDataSourceResultAsync(request,
                    e => e.Id,
                    e => e.ParentId,
                    e => e
                );

            if (data == null)
                return NotFound();

            return Json(data);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Role Permission")]
        public async Task<IActionResult> SaveRolePermission(string RoleId)
        {
            var inputData = Request.Form.Where(a => a.Key.Contains("item"));
            if (!inputData.Any())
            {
                TempData.Put("Notification", _notification.GlobalSuccess());
                return RedirectToAction(nameof(RolePermission), new { id = RoleId });
            }

            var data = await db.SystemSecurityRolePermissions.Where(a => a.RoleId.Equals(RoleId)).ToListAsync();

            foreach (var item in inputData)
            {
                long id = Convert.ToInt64(item.Key.Replace("item[", "").Replace("]", ""));

                string permissions = item.Value;

                var dataItem = data.Single(a => a.Id.Equals(id));
                dataItem.PermissionType = permissions;
            }

            db.UpdateRange(data.AsEnumerable());

            try
            {
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
                return RedirectToAction(nameof(RolePermission), new { id = RoleId });
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        public async Task CreateDefaultSecurityUserPermission(string userId)
        {
            var data = await (from a in db.SystemModule
                              join b in db.SystemSubModule on a.Id equals b.ModuleId
                              join c in db.SystemFunction on b.Id equals c.SubModuleId
                              select new { a, b, c }).ToListAsync();

            var modules = data.Select(a => a.a).Distinct().ToList();
            var subs = data.Select(a => a.b).Distinct().ToList();
            var funcs = data.Select(a => a.c).Distinct().ToList();

            List<SystemSecurityUserPermission> moduleList = new();
            foreach (var module in modules)
            {
                moduleList.Add(new SystemSecurityUserPermission
                {
                    ModuleId = module.Id,
                    PermissionType = ((byte)SystemPermissionTypes.NotSet).ToString(),
                    UserId = userId
                });
            }
            db.AddRange(moduleList.AsEnumerable());
            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }

            List<SystemSecurityUserPermission> subModuleList = new();
            foreach (var sub in subs)
            {
                var module = moduleList.Single(a => a.ModuleId.Equals(sub.ModuleId));
                subModuleList.Add(new SystemSecurityUserPermission
                {
                    ParentId = module.Id,
                    SubModuleId = sub.Id,
                    PermissionType = ((byte)SystemPermissionTypes.NotSet).ToString(),
                    UserId = userId
                });
            }
            db.AddRange(subModuleList.AsEnumerable());
            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }

            List<SystemSecurityUserPermission> functionList = new();
            foreach (var func in funcs)
            {
                var subModule = subModuleList.Single(a => a.SubModuleId.Equals(func.SubModuleId));
                functionList.Add(new SystemSecurityUserPermission
                {
                    ParentId = subModule.Id,
                    FunctionId = func.Id,
                    PermissionType = ((byte)SystemPermissionTypes.NotSet).ToString(),
                    UserId = userId
                });
            }
            db.AddRange(functionList.AsEnumerable());
            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task CreateDefaultSecurityRolePermission(string roleId)
        {
            var data = await (from a in db.SystemModule
                              join b in db.SystemSubModule on a.Id equals b.ModuleId
                              join c in db.SystemFunction on b.Id equals c.SubModuleId
                              select new { a, b, c }).ToListAsync();

            var modules = data.Select(a => a.a).Distinct().ToList();
            var subs = data.Select(a => a.b).Distinct().ToList();
            var funcs = data.Select(a => a.c).Distinct().ToList();

            List<SystemSecurityRolePermission> moduleList = new();
            foreach (var module in modules)
            {
                moduleList.Add(new SystemSecurityRolePermission
                {
                    ModuleId = module.Id,
                    PermissionType = ((byte)SystemPermissionTypes.Deny).ToString(),
                    RoleId = roleId
                });
            }
            db.AddRange(moduleList.AsEnumerable());
            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }

            List<SystemSecurityRolePermission> subModuleList = new();
            foreach (var sub in subs)
            {
                var module = moduleList.Single(a => a.ModuleId.Equals(sub.ModuleId));
                subModuleList.Add(new SystemSecurityRolePermission
                {
                    ParentId = module.Id,
                    SubModuleId = sub.Id,
                    PermissionType = ((byte)SystemPermissionTypes.Deny).ToString(),
                    RoleId = roleId
                });
            }
            db.AddRange(subModuleList.AsEnumerable());
            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }

            List<SystemSecurityRolePermission> functionList = new();
            foreach (var func in funcs)
            {
                var subModule = subModuleList.Single(a => a.SubModuleId.Equals(func.SubModuleId));
                functionList.Add(new SystemSecurityRolePermission
                {
                    ParentId = subModule.Id,
                    FunctionId = func.Id,
                    PermissionType = ((byte)SystemPermissionTypes.Deny).ToString(),
                    RoleId = roleId
                });
            }
            db.AddRange(functionList.AsEnumerable());
            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
