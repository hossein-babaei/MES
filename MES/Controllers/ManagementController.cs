using Helpers;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MES.Attributes;
using MES.Data;
using MES.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Controllers
{
    public class ManagementController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IWebHostEnvironment _environment;
        private readonly GenerateViewNotification _notification;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<MessageResource> _localizer;
        private readonly string culture = CultureInfo.CurrentCulture.Name;

        public ManagementController(
            ApplicationDbContext context,
            IWebHostEnvironment environment,
            GenerateViewNotification notification,
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<MessageResource> localizer)
        {
            db = context;
            _environment = environment;
            _notification = notification;
            _roleManager = roleManager;
            _userManager = userManager;
            _localizer = localizer;
        }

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
            return PartialView("~/Views/Management/Create/User.cshtml");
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
                    TempData.Put("Notification", _notification.GlobalSuccess());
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

            ViewData["UserRoles"] = await _userManager.GetRolesAsync(user);
            ViewData["Roles"] = await _roleManager.Roles.OrderBy(a => a.Name).ToListAsync();

            return View("~/Views/Management/Edit/User.cshtml", new EditUserVM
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
    }
}
