using Helpers;
using MES.Extenstions;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MES.Mvc.Configurations;
using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Application.ViewModels;
using System;
using MES.Application.Library.Extensions;
using System.Collections.Generic;
using MES.Application.Library.StaticContents;
using X.PagedList;

namespace MES.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IWebHostEnvironment _environment;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IStringLocalizer<MessageResource> _localizer;
        private readonly string culture = CultureInfo.CurrentCulture.Name;

        public AccountController(
            ApplicationDbContext context,
            IWebHostEnvironment environment,
            GenerateViewNotification notification,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IStringLocalizer<MessageResource> localizer)
        {
            db = context;
            _environment = environment;
            _notification = notification;
            _userManager = userManager;
            _signInManager = signInManager;
            _localizer = localizer;
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit User Info")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            return View(await _userManager.Users.Select(a => new ProfileVM
            {
                Avatar = a.Avatar,
                Email = a.Email,
                Firstname = a.Firstname,
                Id = a.Id,
                Lastname = a.Lastname,
                PhoneNumber = a.PhoneNumber
            }).FirstAsync(a => a.Id.Equals(userId)));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Upload Avatar")]
        public async Task<IActionResult> UploadAvatar(string id, IFormFile inputImage)
        {
            string referer = Request.Headers["Referer"].ToString();

            if (inputImage == null) return Redirect(referer);

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["Your request is not valid."].ToString()));
                return Redirect(referer);
            }

            var validTypes = new string[] { "image/jpeg", "image/png" };
            if (!validTypes.Contains(inputImage.ContentType))
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["This image type is not allowed."].ToString()));
                return Redirect(referer);
            }

            string path = Path.Combine(_environment.WebRootPath, "img\\avatar");
            string ext = Path.GetExtension(inputImage.FileName).ToLower();
            var fileName = id + ext;

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            if (!string.IsNullOrEmpty(user.Avatar))
            {
                var currentAvatarPath = Path.Combine(_environment.WebRootPath, "img\\avatar", user.Avatar);
                if (System.IO.File.Exists(currentAvatarPath))
                    System.IO.File.Delete(currentAvatarPath);
            }

            using (var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create))
            {
                await inputImage.CopyToAsync(stream);
            }
            user.Avatar = fileName;

            var res = await _userManager.UpdateAsync(user);
            if (res.Succeeded)
            {
                Response.HttpContext.Session.SetString("Avatar", fileName);
                TempData.Put("Notification", _notification.GlobalSuccess());
            }
            else
                TempData.Put("Notification", _notification.CustomError(_localizer["The opration was not successful."].ToString()));
            return Redirect(referer);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit User Info")]
        public async Task<IActionResult> EditUserInfo(ProfileVM input)
        {
            string referer = Request.Headers["Referer"].ToString();
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(referer);
            }

            var user = await _userManager.FindByIdAsync(input.Id);
            if (user == null)
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["Your request is not valid."].ToString()));
                return Redirect(referer);
            }

            user.Firstname = input.Firstname;
            user.Lastname = input.Lastname;

            if (user.PhoneNumber != input.PhoneNumber && user.PhoneNumberConfirmed)
                user.PhoneNumberConfirmed = false;

            user.PhoneNumber = input.PhoneNumber;

            if (user.Email != input.Email && user.EmailConfirmed)
                user.EmailConfirmed = false;

            user.Email = input.Email;

            var res = await _userManager.UpdateAsync(user);
            if (res.Succeeded)
                TempData.Put("Notification", _notification.GlobalSuccess());
            else
                TempData.Put("Notification", _notification.CustomError(_localizer["The opration was not successful."].ToString()));

            return Redirect(referer);
        }

        [HttpGet]
        [AllowAnonymous]
        [Display(Name = "Login Form")]
        public async Task<IActionResult> Login()
        {
            var languageId = await db.SystemLanguage.Where(a => a.Name.Equals(culture)).Select(a => a.Id).SingleAsync();
            ViewData["Slider"] = await db.SystemLoginSlider.AsNoTracking().Where(a => a.LanguageId.Equals(languageId)).OrderBy(a => a.Sequence).ToListAsync();
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [Display(Name = "Login Operation")]
        public async Task<IActionResult> Login(LoginVM Input)
        {
            if (ModelState.IsValid)
            {
                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, set lockoutOnFailure: true

                Input.Password = Input.Password.PersianToEnglish();
                Input.Username = Input.Username.PersianToEnglish();
                var result = await _signInManager.PasswordSignInAsync(userName: Input.Username, password: Input.Password, isPersistent: true, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    var user = await _userManager.FindByNameAsync(Input.Username);

                    var returnUrl = Request.Form["returnUrl"].ToString();
                    if (!string.IsNullOrWhiteSpace(returnUrl))
                    {
                        return LocalRedirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Home");
                }
                if (result.RequiresTwoFactor)
                {
                    return RedirectToAction("LoginWith2fa");
                }
                if (result.IsLockedOut)
                {
                    var user = await _userManager.FindByNameAsync(Input.Username);
                    if (!string.IsNullOrWhiteSpace(user.LockoutReason))
                    {
                        TempData["msg"] = user.LockoutReason + " |danger";
                    }
                    return RedirectToAction("Lockout");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Login error! You may have entered your username or password incorrectly.");
                }
            }
            return RedirectToAction(nameof(Login));
        }

        [AllowAnonymous]
        public async Task<IActionResult> Logout(string returnUrl = null)
        {
            await _signInManager.SignOutAsync();

            TempData.Put("Notification", _notification.CustomSuccess(_localizer["You have successfully logged out."].ToString()));

            if (returnUrl != null)
            {
                return LocalRedirect(returnUrl);
            }
            else
            {
                return RedirectToAction(nameof(Login));
            }
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Change Password Form")]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [Display(Name = "Change Password Operation")]
        public async Task<IActionResult> ChangePassword(ChangePasswordVM m)
        {
            if (!ModelState.IsValid)
                return View();

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            m.OldPassword = m.OldPassword.PersianToEnglish();
            m.NewPassword = m.NewPassword.PersianToEnglish();
            var changePasswordResult = await _userManager.ChangePasswordAsync(user, m.OldPassword, m.NewPassword);
            if (!changePasswordResult.Succeeded)
            {
                foreach (var error in changePasswordResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View();
            }

            await _signInManager.RefreshSignInAsync(user);
            TempData.Put("Notification", _notification.GlobalSuccess());

            return View();
        }

        [Authorize]
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Register(CreateUserViewModel input)
        {
            var user = new ApplicationUser
            {
                Email = input.Email,
                EmailConfirmed = false,
                Firstname = input.Firstname,
                Lastname = input.Lastname,
                PhoneNumber = input.PhoneNumber,
                PhoneNumberConfirmed = false,
                UserName = input.UserName,
                AccessibleFromIpAddesses = input.AccessibleFromIpAddesses,
                AccessibleFromPcNames = string.IsNullOrWhiteSpace(input.AccessibleFromPcNames) ? System.Net.Dns.GetHostEntry(HttpContext.Connection.RemoteIpAddress).HostName : input.AccessibleFromPcNames
            };

            if (!string.IsNullOrWhiteSpace(input.ValidFromDateString))
            {
                var date = input.ValidFromDateString.PersianToEnglish().Split('/');
                user.ValidFrom = new DateTime(Convert.ToInt32(date[0]), Convert.ToInt32(date[1]), Convert.ToInt32(date[2]), CultureInfo.CurrentCulture.Calendar);
            }

            if (!string.IsNullOrWhiteSpace(input.ValidToDateString))
            {
                var date = input.ValidToDateString.PersianToEnglish().Split('/');
                user.ValidTo = new DateTime(Convert.ToInt32(date[0]), Convert.ToInt32(date[1]), Convert.ToInt32(date[2]), CultureInfo.CurrentCulture.Calendar);
            }

            var notifications = new List<Application.Library.PresentationNotifier.PresentationNotifierModel>();
            var result = await _userManager.CreateAsync(user, input.Password);
            if (result.Succeeded)
            {
                if (input.Avatar is not null)
                {
                    string path = Path.Combine(_environment.WebRootPath, "img", "avatar");
                    string name = user.Id + FileUploader.GetFileExtension(input.Avatar);
                    await FileUploader.Upload(input.Avatar, path, name);
                    user.Avatar = name;

                    var updateResult = await _userManager.UpdateAsync(user);
                    if (!result.Succeeded)
                    {
                        foreach (var err in result.Errors)
                            notifications.Add(new Application.Library.PresentationNotifier.PresentationNotifierModel
                            {
                                Description = _localizer[err.Description],
                                Title = _localizer["Exception"],
                                Type = ViewNotificationTypes.error
                            });

                        TempData.Put("NotificationList", notifications);

                        return View();
                    }
                }

                notifications.Add(new Application.Library.PresentationNotifier.PresentationNotifierModel
                {
                    Description = _localizer[Application.Library.Messages.SuccessMessage.OperationSuccess],
                    Title = _localizer["Success"],
                    Type = ViewNotificationTypes.success
                });
            }
            else
                foreach (var err in result.Errors)
                    notifications.Add(new Application.Library.PresentationNotifier.PresentationNotifierModel
                    {
                        Description = _localizer[err.Description],
                        Title = _localizer["Exception"],
                        Type = ViewNotificationTypes.error
                    });

            TempData.Put("NotificationList", notifications);
            return RedirectToAction(nameof(Register));
        }

        [HttpGet]
        public async Task<IActionResult> SystemUser(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["DefaultPassword"] = ConfigurationManager.AppSetting["Config:DefaultPassword"];

            ViewData["Data"] = await _userManager.Users.AsNoTracking().OrderByDescending(a => a.RegisterDate).ToPagedListAsync(pageNum, pageSize);
            return View();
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
