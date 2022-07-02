using Helpers;
using MES.Application.Interfaces;
using MES.Application.Interfaces.System;
using MES.Application.Library.Attributes;
using MES.Application.Library.Configurations;
using MES.Application.Library.Enums;
using MES.Application.Library.Extensions;
using MES.Application.Library.Extenstions;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.Models;
using MES.Application.Library.PresentationNotifier;
using MES.Application.Library.SmsSender;
using MES.Application.Library.SmsSender.Models;
using MES.Application.Library.StaticContents;
using MES.Application.ViewModels;
using MES.Application.ViewModels.System;
using MES.Application.Web.Extensions;
using MES.Application.Web.Interfaces;
using MES.Domain.Base.Interfaces;
using MES.Domain.Models;
using MES.Hubs;
using MES.Mvc.Helpers;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using SmsIrRestfulNetCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class AccountController : BaseController
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ISystemUserService _userService;
        private readonly IWebHostEnvironment _environment;
        private readonly IDistributedCache _distributedCache;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ISystemCompanySmsSettingService _smsSettingService;
        private readonly ISystemCompanySmsTemplateService _smsTemplateService;
        private readonly ISystemSecurityUserPermissionService _userPermissionService;
        private readonly ISystemSecurityUserPermissionTypeService _userPermissionTypeService;
        private readonly IMemoryCacheEntryUpdater _memoryCacheEntryUpdater;
        private readonly IExecuteSqlRawAsyncService _executeSqlRawAsyncService;
        private readonly IGlobalSearchService _globalSearchService;

        public AccountController(
            IHubContext<SystemHub> systemHub,
            IUnitOfWork unitOfWork,
            IMemoryCache memoryCache,
            ISystemUserService userService,
            IWebHostEnvironment environment,
            IDistributedCache distributedCache,
            GenerateViewNotification notification,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            SignInManager<ApplicationUser> signInManager,
            ISystemCompanySmsSettingService smsSettingService,
            ISystemCompanySmsTemplateService smsTemplateService,
            ISystemSecurityUserPermissionService userPermissionService,
            ISystemSecurityUserPermissionTypeService userPermissionTypeService,
            IStringLocalizer<MessageResource> localizer,
            IMemoryCacheEntryUpdater memoryCacheEntryUpdater,
            IExecuteSqlRawAsyncService executeSqlRawAsyncService, IGlobalSearchService globalSearchService) : base(unitOfWork, systemHub, localizer)
        {
            _memoryCache = memoryCache;
            _userService = userService;
            _environment = environment;
            _distributedCache = distributedCache;
            _notification = notification;
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _smsSettingService = smsSettingService;
            _smsTemplateService = smsTemplateService;
            _userPermissionService = userPermissionService;
            _userPermissionTypeService = userPermissionTypeService;
            _memoryCacheEntryUpdater = memoryCacheEntryUpdater;
            _executeSqlRawAsyncService = executeSqlRawAsyncService;
            _globalSearchService = globalSearchService;
        }



        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit User Info")]
        [ActionFunction("User Profile")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            return View(await _userManager.Users.Select(a => new ProfileViewModel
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
        [ActionFunction("User Profile")]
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
                //updating cache
                await _memoryCacheEntryUpdater.UpdateUserProfileCache(user.Id, user.UserName);
                await _memoryCacheEntryUpdater.UpdateUserProfileListCache();

                TempData.Put("Notification", _notification.GlobalSuccess());
            }
            else
                TempData.Put("Notification", _notification.CustomError(_localizer["The opration was not successful."].ToString()));
            return Redirect(referer);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit User Info")]
        [ActionFunction("User Profile", "ProfileViewModel")]
        public async Task<IActionResult> EditUserInfo(ProfileViewModel input)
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
            {
                //updating cache
                await _memoryCacheEntryUpdater.UpdateUserProfileCache(user.Id, user.UserName);
                await _memoryCacheEntryUpdater.UpdateUserProfileListCache();

                TempData.Put("Notification", _notification.GlobalSuccess());
            }
            else
                TempData.Put("Notification", _notification.CustomError(_localizer["The opration was not successful."].ToString()));

            return Redirect(referer);
        }

        [HttpGet]
        [AllowAnonymous]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Login Form")]
        [ActionFunction("User Profile")]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Login Operation")]
        [ActionFunction("User Profile", "LoginViewModel")]
        public async Task<IActionResult> Login(LoginViewModel Input)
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

                    //updating activity tracking distributed cache
                    var cachedTrackingData = JsonConvert.DeserializeObject<List<ActivityTrackingModel>>(_distributedCache.GetString(DistributedCacheIds.ActivityTracker.ToString()));
                    var activityCoockieValue = Request.Cookies["Activity"];
                    foreach (var item in cachedTrackingData.Where(a => a.UserId.Equals(activityCoockieValue)).ToList())
                        item.UserId = user.Id;
                    _distributedCache.SetString
                           (DistributedCacheIds.ActivityTracker.ToString(),
                           JsonConvert.SerializeObject(cachedTrackingData),
                           new DistributedCacheEntryOptions { SlidingExpiration = TimeSpan.FromHours(2) });
                    //

                    var returnUrl = Request.Form["returnUrl"].ToString();
                    if (!string.IsNullOrWhiteSpace(returnUrl))
                    {
                        return LocalRedirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Home");
                }
                else if (result.RequiresTwoFactor)
                {
                    return RedirectToAction("LoginWith2fa");
                }
                else if (result.IsLockedOut)
                {
                    var user = await _userManager.FindByNameAsync(Input.Username);
                    if (!string.IsNullOrWhiteSpace(user.LockoutReason))
                    {
                        TempData["msg"] = user.LockoutReason + " |danger";
                    }
                    return RedirectToAction("Lockout");
                }
                else if (result.IsNotAllowed)
                {
                    //Todo: redirect user to confirm phone number
                    var user = await _userManager.FindByNameAsync(Input.Username);
                    if (string.IsNullOrWhiteSpace(user.PhoneNumber))
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["Your mobile number is not registered. So you can not login."].ToString()));
                        return RedirectToAction(nameof(Login));
                    }
                    if (!await _userManager.IsPhoneNumberConfirmedAsync(user))
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["Your phone number is not confirmed"].ToString()));
                        return RedirectToAction(nameof(SendNewCodePost), new { UserName = user.UserName });
                    }
                }
                else
                {
                    var user = await _userManager.FindByNameAsync(Input.Username);
                    if (string.IsNullOrWhiteSpace(user.PhoneNumber))
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["Your mobile number is not registered. So you can not login."].ToString()));
                        return RedirectToAction(nameof(Login));
                    }
                    if (!await _userManager.IsPhoneNumberConfirmedAsync(user))
                    {
                        TempData.Put("Notification", _notification.CustomError(_localizer["Your phone number is not confirmed"].ToString()));
                        return RedirectToAction(nameof(SendNewCodePost), new { UserName = user.UserName });
                    }
                    TempData.Put("Notification", _notification.CustomError(_localizer["Login error! You may have entered your username or password incorrectly."].ToString()));
                }
            }
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [AllowAnonymous]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Confirm Phone Number")]
        [ActionFunction("User Profile")]
        public IActionResult ConfirmPhoneNumber()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ActionType(SystemRouteTypes.Execute)]
        [ActionFunction("User Profile", "ConfirmPhoneNumberViewModel")]
        public async Task<IActionResult> ConfirmPhoneNumber(ConfirmPhoneNumberViewModel Input)
        {
            if (ModelState.IsValid)
            {
                string username = HttpContext.Request.Cookies["UserName"];
                if (string.IsNullOrWhiteSpace(username))
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["Your username has been expired"]));
                    return RedirectToAction(nameof(SendNewCode));
                }

                Input.Code = Input.Code.PersianToEnglish();
                var user = await _userManager.FindByNameAsync(username);
                var result = await _userManager.ChangePhoneNumberAsync(user, user.PhoneNumber, Input.Code);
                if (result.Succeeded)
                {
                    if (result.Succeeded)
                    {
                        TempData.Put("Notification", _notification.GlobalSuccess());
                        return RedirectToAction("Login");
                    }
                    else
                        foreach (var err in result.Errors)
                        {
                            TempData.Put("NotificationList", new List<PresentationNotifierModel> {
                            new PresentationNotifierModel
                            {
                                Description = _localizer[err.Description],
                                Title = _localizer["Exception"],
                                Type = ViewNotificationTypes.error
                            }
                            });
                        }
                }
                else
                    TempData.Put("Notification", _notification.CustomError(_localizer["Code is not valid"]));
            }
            TempData.Put("Notification", _notification.CustomError(_localizer["Your request is not valid"]));

            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Send New Code")]
        [ActionFunction("User Profile")]
        public IActionResult SendNewCode(string UserName)
        {
            if (!string.IsNullOrWhiteSpace(UserName))
                ViewData["UserName"] = UserName;

            return View();
        }

        [AllowAnonymous]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Send New Code")]
        [ActionFunction("User Profile", "SendNewCodeViewModel")]
        public async Task<IActionResult> SendNewCodePost(SendNewCodeViewModel Input)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByNameAsync(Input.UserName);
                if (user != null)
                {
                    var code = await _userManager.GenerateChangePhoneNumberTokenAsync(user, user.PhoneNumber);

                    var smsConfig = await _smsSettingService.GetDefaultCredentialsByCompanyId(1);
                    var res = SmsSender.Send(new SmsSenderModel
                    {
                        Key = smsConfig.Username,
                        Secret = smsConfig.Password,
                        UltraFastSend = new UltraFastSend()
                        {
                            Mobile = Convert.ToInt64(user.PhoneNumber),
                            TemplateId = Convert.ToInt32(await _smsTemplateService.GetTemplateCodeByType(smsConfig.Id, SmsTemplateType.Confirmation)),
                            ParameterArray = new List<UltraFastParameters>()
                            {
                                new UltraFastParameters()
                                {
                                    Parameter = "Code", ParameterValue = code
                                }
                            }.ToArray()
                        }
                    });
                    if (res.IsSuccessful)
                    {
                        HttpContext.Response.Cookies.Append("UserName", user.UserName, new CookieOptions { Expires = DateTime.Now.AddMinutes(15) });
                        ViewData["PhoneNumber"] = user.PhoneNumber;
                        return RedirectToAction(nameof(ConfirmPhoneNumber));
                    }
                }
            }
            TempData.Put("Notification", _notification.CustomError(_localizer["Your request is not valid"]));
            return View();
        }

        [AllowAnonymous]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Log Out")]
        [ActionFunction("User Profile")]
        public async Task<IActionResult> Logout(string returnUrl = null)
        {
            string userId = _userManager.GetUserId(User);
            await _signInManager.SignOutAsync();

            _memoryCache.Remove($"{MemoryCacheIds.UserProfile}-{userId}");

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
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Change Password Form")]
        [ActionFunction("User Profile")]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Change Password Operation")]
        [ActionFunction("User Profile", "ChangePasswordViewModel")]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel m)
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

        [HttpGet]
        [Display(Name = "Register User")]
        [ActionFunction("System User Management")]
        public async Task<IActionResult> Register()
        {
            ViewData["Roles"] = await _roleManager.Roles.OrderBy(a => a.Name).ToListAsync();
            return View("~/Views/Account/Create/Register.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Register User")]
        [ActionFunction("System User Management", "CreateUserViewModel")]
        public async Task<IActionResult> Register(CreateUserViewModel input)
        {
            if (input.AccessibleFromIpAddesses == null) input.AccessibleFromIpAddesses = new List<string>();
            if (input.AccessibleFromPcNames == null) input.AccessibleFromPcNames = new List<string>();

            var user = new ApplicationUser
            {
                Email = input.Email,
                EmailConfirmed = false,
                Firstname = input.Firstname,
                Lastname = input.Lastname,
                PhoneNumber = input.PhoneNumber,
                PhoneNumberConfirmed = false,
                UserName = input.UserName,
                AccessibleFromIpAddesses = input.AccessibleFromIpAddesses.Any() ? string.Join(";;", input.AccessibleFromIpAddesses) : string.Empty,
                AccessibleFromPcNames = input.AccessibleFromPcNames.Any() ?
                string.Join(";;", input.AccessibleFromPcNames) :
                System.Net.Dns.GetHostEntry(HttpContext.Connection.RemoteIpAddress).HostName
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

            var notifications = new List<PresentationNotifierModel>();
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
                            notifications.Add(new PresentationNotifierModel
                            {
                                Description = _localizer[err.Description],
                                Title = _localizer["Exception"],
                                Type = ViewNotificationTypes.error
                            });

                        TempData.Put("NotificationList", notifications);

                        return View();
                    }
                }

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

                    var createPermissionDefaultsResult = await _userPermissionService.CreateSecurityUserPermissionDefaultsForUser(user.Id);
                    if (!createPermissionDefaultsResult.Any(a => a.Type.Equals(ViewNotificationTypes.error)))
                    {
                        try
                        {
                            await SaveChanges();
                            await _executeSqlRawAsyncService.CreateSecurityUserPermissionTreeId();
                        }
                        catch (Exception e)
                        {
                            TempData.Put("Notification", _notification.GlobalException(e));
                            return Redirect(Request.Headers["Referer"].ToString());
                        }
                    }
                    else
                        notifications.AddRange(createPermissionDefaultsResult);
                }
                else
                    TempData.Put("Notification", _notification.CustomError(_localizer["The user was successfully registered but an error occurred while assigning the role to the user."].ToString()));

                var userProfileListCache = _memoryCache.Get<List<UserProfileModel>>(MemoryCacheIds.UserProfileList.ToString());
                userProfileListCache.Add(new UserProfileModel
                {
                    Avatar = user.Avatar,
                    Firstname = user.Firstname,
                    Lastname = user.Lastname,
                    Id = user.Id
                });

                //updating cache
                await _memoryCacheEntryUpdater.UpdateUserProfileListCache();

                notifications.Add(new PresentationNotifierModel
                {
                    Description = _localizer[Application.Library.Messages.SuccessMessage.OperationSuccess],
                    Title = _localizer["Success"],
                    Type = ViewNotificationTypes.success
                });
            }
            else
                foreach (var err in result.Errors)
                    notifications.Add(new PresentationNotifierModel
                    {
                        Description = _localizer[err.Description],
                        Title = _localizer["Exception"],
                        Type = ViewNotificationTypes.error
                    });

            TempData.Put("NotificationList", notifications);
            return RedirectToAction(nameof(Register));
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "System User Management List")]
        [ActionFunction("System User Management")]
        public async Task<IActionResult> SystemUser(int? p, int? size)
        {
            ViewData["DefaultPassword"] = ConfigurationManager.AppSetting["Config:DefaultPassword"];

            ViewData["Data"] = await _userService.SystemUserList(p, size);
            return View();
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Get Edit User")]
        [ActionFunction("System User Management")]
        public async Task<IActionResult> EditUser(string id)
        {
            return View("~/Views/Account/Edit/User.cshtml", await _userService.GetEdit(id));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit User")]
        [ActionFunction("System User Management", "EditUserViewModel")]
        public async Task<IActionResult> EditUser(EditUserViewModel input, string[] ipList, string[] pcNames, IFormFile pic)
        {
            if (ModelState.IsValid)
            {
                input.PhoneNumber = input.PhoneNumber.PersianToEnglish();
                if (!input.PhoneNumber.IsNumber())
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["The entered mobile number must be a number."].ToString()));
                    return Redirect(Request.Headers["Referer"].ToString());
                }
                if (await _userService.PhoneNumberIsDuplicate(input.PhoneNumber, input.Id))
                {
                    TempData.Put("Notification", _notification.CustomError(_localizer["The mobile number entered in the system is registered."].ToString()));
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                var notifications = new List<PresentationNotifierModel>();

                var user = await _userManager.FindByIdAsync(input.Id);

                user.Firstname = input.Firstname;
                user.Lastname = input.Lastname;
                user.Email = input.Email;
                user.PhoneNumber = input.PhoneNumber;
                user.PhoneNumberConfirmed = input.PhoneNumberConfirmed;
                user.UserName = input.UserName;
                user.AccessibleFromIpAddesses = ipList.Any() ? string.Join(";;", ipList) : string.Empty;
                user.AccessibleFromPcNames = pcNames.Any() ? string.Join(";;", pcNames) : System.Net.Dns.GetHostEntry(HttpContext.Connection.RemoteIpAddress).HostName;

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
                    notifications.Add(new PresentationNotifierModel
                    {
                        Description = _localizer[Application.Library.Messages.SuccessMessage.OperationSuccess],
                        Title = _localizer["Success"],
                        Type = ViewNotificationTypes.success
                    });

                    if (!await _userPermissionService.IsUserHasPermission(user.Id))
                    {
                        var createPermissionDefaultsResult = await _userPermissionService.CreateSecurityUserPermissionDefaultsForUser(user.Id);
                        if (!createPermissionDefaultsResult.Any(a => a.Type.Equals(ViewNotificationTypes.error)))
                        {
                            try
                            {
                                await SaveChanges();
                                await _executeSqlRawAsyncService.CreateSecurityUserPermissionTreeId();
                            }
                            catch (Exception e)
                            {
                                TempData.Put("Notification", _notification.GlobalException(e));
                                return Redirect(Request.Headers["Referer"].ToString());
                            }
                        }
                        else
                            notifications.AddRange(createPermissionDefaultsResult);
                    }

                    var userProfileListCache = _memoryCache.Get<List<UserProfileModel>>(MemoryCacheIds.UserProfileList.ToString());
                    var userProfile = userProfileListCache.SingleOrDefault(a => a.Id.Equals(user.Id));
                    userProfile.Firstname = user.Firstname;
                    userProfile.Lastname = user.Lastname;
                    userProfile.Avatar = user.Avatar;

                    TempData.Put("NotificationList", notifications);

                    //updating cache
                    await _memoryCacheEntryUpdater.UpdateUserProfileCache(user.Id, user.UserName);
                    await _memoryCacheEntryUpdater.UpdateUserProfileListCache();

                    return RedirectToAction(nameof(EditUser));
                }
                else
                {
                    foreach (var err in update.Errors)
                        notifications.Add(new PresentationNotifierModel
                        {
                            Description = _localizer[err.Description],
                            Title = _localizer["Exception"],
                            Type = ViewNotificationTypes.error
                        });
                }
            }
            else
                TempData.Put("Notification", _notification.GlobalFormInvalid());
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "User Lock (Ajax)")]
        [ActionFunction("System User Management")]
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
        [ActionFunction("System User Management")]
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
        [ActionFunction("System User Management")]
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
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "User Roles Management")]
        [ActionFunction("System User Management")]
        public async Task<IActionResult> UserRoles(string id, int? p, int? size)
        {
            ViewData["UserId"] = id;
            var userRoles = await _userService.SystemUserRoles(id);
            ViewData["Roles"] = await _roleManager.Roles.Where(a => !userRoles.Select(a => a.Name).Contains(a.Name)).OrderBy(a => a.Name).ToListAsync();
            ViewData["UserRoles"] = userRoles.ToPagedList(p ?? 1, size ?? PagedListDefaults.GetPageSize());
            return View();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Set Role To User")]
        [ActionFunction("System User Management")]
        public async Task<IActionResult> SetRoleToUser(string roleId, string userId)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role is null) return NotFound();

            var result = await _userManager.AddToRoleAsync(await _userManager.FindByIdAsync(userId), role.Name);
            if (result.Succeeded)
            {
                //todo set permissions
                ViewData["UserRoles"] = await _userService.SystemUserRoles(userId, 1, PagedListDefaults.GetPageSize());
                return PartialView("_SetRoleToUser");
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "RemoveRoleFromUser")]
        [ActionFunction("System User Management")]
        public async Task<IActionResult> RemoveRoleFromUser(string roleId, string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var role = await _roleManager.FindByIdAsync(roleId);

            if (user == null || role == null)
                return NotFound();

            var result = await _userManager.RemoveFromRoleAsync(user, role.Name);
            if (result.Succeeded)
            {
                //todo set permissions
                ViewData["UserRoles"] = await _userService.SystemUserRoles(userId, 1, PagedListDefaults.GetPageSize());
                return PartialView("_SetRoleToUser");
            }
            else
            {
                return BadRequest();
            }
        }

        #region UserPermission
        [HttpGet("/{controller}/{action}/{userId}")]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "User Permission")]
        [ActionFunction("System User Permission")]
        public IActionResult UserPermission(string userId)
        {
            ViewData["UserId"] = userId;
            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "User Permission Tree Data")]
        [ActionFunction("System User Permission")]
        public async Task<IActionResult> UserPermission_Tree(string userId, long? itemId, int? level, string cacheId)
        {
            if (_memoryCache.TryGetValue($"searchData-{cacheId}", out PagedListRequestModel searchData))
            {
                return UserPermission_Search(searchData);
            }
            else
            {
                if (!_memoryCache.TryGetValue(cacheId, out List<SystemSecurityUserPermissionTreeViewModel> data))
                {
                    data = await _userPermissionService.GetTreeByUserId(userId);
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

                return PartialView("_UserPermission", data.Where(a => a.IsVisible).OrderBy(a => a.TreeId));
            }
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Search In User Permission Tree Cache")]
        [ActionFunction("System User Permission", "TreeSearchDataModel")]
        public IActionResult UserPermission_Search(PagedListRequestModel request)
        {
            if (string.IsNullOrEmpty(request.CacheId))
                return BadRequest();

            var searchData = (List<SystemSecurityUserPermissionTreeViewModel>)_memoryCache.Get(request.CacheId);
            List<SystemSecurityUserPermissionTreeViewModel> searchData1 = searchData.Select(o => o.ShallowCopy()).ToList();

            var param0 = Expression.Parameter(typeof(SystemPermissionTypes));
            List<(string EnumName, int Index)> enumList = new()
            {
                new("SystemPermissionTypes", 0)
            };

            var searchIds = searchData1.AsQueryable().Where(_globalSearchService.MakeExpression<SystemSecurityUserPermissionTreeViewModel>(request, nameof(SystemSecurityUserPermissionTreeViewModel.Id), "desc")).Select(o => o.Id).ToList();
            /*searchData1.AsQueryable().Where(_advancedSearch.MakeWhereCondition(request.Input, "SystemSecurityUserPermissionTreeViewModel", enumList), param0).Select(o => o.Id).ToList();*/
            searchData1 = searchData1.GetSearchTree(searchIds).ToList();

            var cacheOption = new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(_memoryCacheTimeout) };
            _memoryCache.Set($"searchData-{request.CacheId}", request, cacheOption);

            ViewData["Request"] = request;
            return PartialView("_UserPermission", searchData1.Where(a => a.IsVisible).OrderBy(a => a.TreeId).ToList());
        }

        [HttpDelete]
        public IActionResult UserPermission_Search(string cacheId)
        {
            _memoryCache.Remove($"searchData-{cacheId}");

            return PartialView("_UserPermission", _memoryCache.Get<List<SystemSecurityUserPermissionTreeViewModel>>(cacheId).Where(a => a.IsVisible).OrderBy(a => a.TreeId));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Change User Permission In Tree Cache")]
        [ActionFunction("System User Permission")]
        public IActionResult ChangeUserPermission(long id, List<SystemPermissionTypes> values, string cacheId)
        {
            //if cache is empty, user must be refresh the page
            if (!_memoryCache.TryGetValue(cacheId, out List<SystemSecurityUserPermissionTreeViewModel> data))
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

            return PartialView("_UserPermission", data.Where(a => a.IsVisible).OrderBy(a => a.TreeId));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Save User Permission From Tree Cache")]
        [ActionFunction("System User Permission")]
        public async Task<IActionResult> SaveUserPermissionChanges(string cacheId)
        {
            if (!_memoryCache.TryGetValue(cacheId, out List<SystemSecurityUserPermissionTreeViewModel> data))
                return NotFound();

            var changedItems = data.Where(a => a.IsChanged).ToList();
            var result = await _userPermissionTypeService.EditUserPermissions(changedItems);

            if (!result.Any(a => a.Type.Equals(ViewNotificationTypes.error)))
            {
                try
                {
                    await SaveChanges();

                    //updating cache
                    var userIdList = data.Select(a => a.UserId).Distinct().ToList();
                    foreach (var userId in userIdList)
                        await _memoryCacheEntryUpdater.UpdateUserSecurityTree(userId, await _userService.GetUserNameById(userId));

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

        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Users Monitoring Page")]
        [ActionFunction("System Users Monitor")]
        public IActionResult UsersMonitor()
        {
            string trackingCacheString = _distributedCache.GetString(DistributedCacheIds.ActivityTracker.ToString());
            if (trackingCacheString is not null)
            {
                var viewData = new List<UsersMonitorViewModel>();
                var trackingData = JsonConvert.DeserializeObject<List<ActivityTrackingModel>>(trackingCacheString);
                var profileCacheKeys = _memoryCache.CacheKeys().Where(a => a.StartsWith(MemoryCacheIds.UserProfile.ToString())).Select(a => a.Remove(0, MemoryCacheIds.UserProfile.ToString().Count() + 1)).ToList();

                foreach (var cacheKey in profileCacheKeys.AsParallel())
                {
                    var relatedToItemTrackingData = trackingData.Where(a => a.UserId.Equals(cacheKey)).ToList();
                    var sessions = relatedToItemTrackingData.Select(a => a.SessionId).Distinct().ToList();
                    if (relatedToItemTrackingData.Any())
                    {
                        var userProfile = _memoryCache.Get<UserProfileModel>($"{MemoryCacheIds.UserProfile}-{cacheKey}");

                        foreach (var item in sessions)
                        {
                            var lastActivityItem = relatedToItemTrackingData.Where(a => a.SessionId.Equals(item)).OrderByDescending(a => a.DateTime).First();
                            viewData.Add(new UsersMonitorViewModel
                            {
                                ActivityId = lastActivityItem.Id,
                                SessionId = item,
                                UserId = cacheKey,
                                Avatar = userProfile.Avatar,
                                DateTime = lastActivityItem.DateTime,
                                DeviceName = lastActivityItem.DeviceName,
                                FunctionName = lastActivityItem.FunctionName,
                                Fullname = userProfile.Firstname + " " + userProfile.Lastname,
                                IpAddress = lastActivityItem.IpAddress,
                                LastActivityPath = $"/{lastActivityItem.Controller}/{lastActivityItem.Action}",
                                TrackingIdList = relatedToItemTrackingData.Where(a => a.SessionId.Equals(item)).Select(a => a.Id).ToList()
                            });
                        }

                        trackingData.RemoveAll(o => relatedToItemTrackingData.Select(o => o.Id).Contains(o.Id));
                    }
                }

                if (trackingData.Any())
                    foreach (var sessionId in trackingData.Select(o => o.SessionId).Distinct())
                    {
                        var item = trackingData.Where(o => o.SessionId.Equals(sessionId)).OrderByDescending(o => o.DateTime).First();
                        viewData.Add(new UsersMonitorViewModel
                        {
                            ActivityId = item.Id,
                            SessionId = item.SessionId,
                            UserId = item.UserId,
                            Avatar = "",
                            DateTime = item.DateTime,
                            DeviceName = item.DeviceName,
                            FunctionName = item.FunctionName,
                            Fullname = _localizer["Anonymous"],
                            IpAddress = item.IpAddress,
                            LastActivityPath = $"/{item.Controller}/{item.Action}",
                            TrackingIdList = new List<string> { item.Id }
                        });
                    }

                return View(viewData.OrderByDescending(a => a.DateTime));
            }

            return View(new List<UsersMonitorViewModel>());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Users Monitor Item Detail")]
        [ActionFunction("System Users Monitor")]
        public async Task<IActionResult> UsersMonitorDetail(string sessionId)
        {
            var trackingData = JsonConvert.DeserializeObject<List<ActivityTrackingModel>>(await _distributedCache.GetStringAsync(DistributedCacheIds.ActivityTracker.ToString()));
            return PartialView("_UsersMonitorDetail", trackingData.Where(a => a.SessionId.Equals(sessionId)).OrderByDescending(a => a.DateTime).ToList());
        }
    }
}
