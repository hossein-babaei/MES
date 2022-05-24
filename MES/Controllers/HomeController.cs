using Helpers;
using MD.PersianDateTime.Standard;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using MES.Mvc.Controllers;
using MES.Application.Library.Enums;
using MES.Application.Library.Localizer;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Base.Interfaces;
using MES.Application.Library.PresentationNotifier;
using System.Collections.Generic;
using MES.Application.Interfaces.Workflow;
using MES.Application.Library.DTO;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using Microsoft.AspNetCore.HttpOverrides;
using MES.Application.Library.Extensions;
using MES.Application.Library.Extenstions;
using MES.Application.Library.Models;
using Microsoft.AspNetCore.SignalR;
using MES.Hubs;
using MES.Infra.Data.MongoClient.Services;
using MES.Infra.Data.MongoClient;
using MES.Application.Library.Attributes;
using MongoDB.Bson;
using MES.Application.Web.Security;
using MES.Application.Web.Extensions;
using MES.Mvc.Helpers;
using Microsoft.Extensions.Localization;
using MES.Application.Library.Extender;
using MES.Application.Web.Interfaces;
using MES.Application.DataSheetModels.System;

namespace MES.Controllers
{
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class HomeController : BaseController
    {

        private readonly ApplicationDbContext db;
        private readonly IDistributedCache _distributedCache;
        private readonly IMemoryCache _memoryCache;
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly LogDetailService _logMonitorService;
        private readonly SystemSubModuleMongoService _systemSubModuleMongoService;
        private readonly ISystemHelpService _systemHelpService;
        private readonly ISystemLanguageService _systemLanguageService;
        private readonly ILuckySheetService _luckySheetService;

        public HomeController(IUnitOfWork unitOfWork, IStringLocalizer<MessageResource> localizer, ApplicationDbContext context, IDistributedCache distributedCache, IMemoryCache memoryCache, ILogger<HomeController> logger, IHubContext<SystemHub> systemHub, UserManager<ApplicationUser> userManager, LogDetailService logMonitorService, SystemSubModuleMongoService systemSubModuleMongoService, ISystemHelpService systemHelpService, ISystemLanguageService systemLanguageService, ILuckySheetService luckySheetService)
             : base(unitOfWork, systemHub, localizer)
        {
            db = context;
            _distributedCache = distributedCache;
            _memoryCache = memoryCache;
            _logger = logger;
            _userManager = userManager;
            _logMonitorService = logMonitorService;
            _systemSubModuleMongoService = systemSubModuleMongoService;
            _systemHelpService = systemHelpService;
            _systemLanguageService = systemLanguageService;
            _luckySheetService = luckySheetService;
        }

        [Authorize("Authorization")]
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Home Page")]
        [ActionFunction("System Dashboard")]
        public async Task<IActionResult> Index()
        {
            //var mongoViews = MongoViews.LogMonitor_View();
            //var mongoDriver = new MongoDriver();

            //await mongoDriver.CreateMongoViewAsync(mongoViews);

            //var x = await _logMonitorService.GetWithPagingAsync();

            //var _logMonitorCollection = new MongoDriver().Database.GetCollection<Infra.Data.MongoClient.Models.LogMonitorModel>("LogMonitor_view");
            //var x = _logMonitorCollection.FindAsync();
            //var commaSeparatedEnum = "0, 10";
            //var arr = commaSeparatedEnum.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(a => (SystemPermissionTypes)Convert.ToInt32(a)).ToList();

            //var x = HttpContext.Request.Host.Value;
            //var xx = Dns.GetHostEntry("10.1.10.229").HostName;
            //await _workflowInfoService.CreateWorkflow(3, _userManager.GetUserId(User), "Step 1", 174, 58, "Test", "<h1>Test</h1>", "", new List<string> { "f3c896a7-b175-439d-b1bd-d219a62c5ecd" },
            //    new List<WorkflowStepDataDTO>() { new WorkflowStepDataDTO { PropertyName = "Id", PropertyType = WorkflowStepDataPropType.PrimaryKey, PropertyValue = "e9b9954c-27b7-4bbd-84a7-483aea6e8261" } });

            //await _unitOfWork.CommitAsync();

            string token = await ApiHelper.GetAuthToken(_userManager, User);

            //var date = UnixTimestamp.ConvertFromUnixTimestamp(1633865704253);

            //var messages = new List<PresentationNotifierModel>();
            //for (int i = 1; i <= 3; i++)
            //{
            //    messages.Add(new PresentationNotifierModel
            //    {
            //        Description = $"Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua {i}",
            //        Title = $"Error {i}",
            //        Type = ViewNotificationTypes.error
            //    });
            //}
            //for (int i = 1; i <= 2; i++)
            //{
            //    messages.Add(new PresentationNotifierModel
            //    {
            //        Description = $"Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua {i}",
            //        Title = $"Success {i}",
            //        Type = ViewNotificationTypes.success
            //    });

            //    messages.Add(new PresentationNotifierModel
            //    {
            //        Description = $"Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua",
            //        Title = $"Success {i}",
            //        Type = ViewNotificationTypes.success
            //    });
            //}

            //TempData.Put("NotificationList", messages);

            //var a = new SystemTranslateViewModel
            //{
            //    Id  = 21808,
            //    Key = "Hossein",
            //    Value = "Hossein111",
            //    LanguageId = 1,
            //    Type = SystemTranslateTypes.PageTitle
            //};
            //await _systemTranslate.Edit(a);

            //await _unitOfWork.CommitAsync();


            //var q = await db.SystemLanguage.Include(a => a.SystemTranslates_LanguageId).ToListAsync();
            //var q2 = await db.SystemLanguage.FromSqlRaw("select         Name AS LanguageName,       DisplayName,       NativeName,       LanguageShortName,       RegionShortName,       IsActive,       IsSystemic, SystemTranslate.Id,       [Key],       Value,       Type,       SystemType,       LanguageId,       SystemTranslate.RowVersion,       SystemTranslate.RowId,       CreateDateTime, LastModifiedDateTime from SystemLanguage join SystemTranslate on SystemLanguage.Id=SystemTranslate.LanguageId ").Join(db.SystemTranslate, a => a.Id, b => b.LanguageId, (a, b) => new { a }).ToListAsync();

            //var x = "ViewsAndContents".GetEnumValue<SystemTranslateTypes>();
            //var data = await db.SystemTranslate.Where("(LanguageId = 1) and Id > 1").ToListAsync();
            //data = data.AsQueryable().Where("Id=2").ToList();
            //var fk = EntityFrameworkExtenstions.GetRelationKey(db, "MES.Domain.Models.SystemLanguage", "MES.Domain.Models.SystemTranslate");

            // var data = await db.SystemTranslate.FromSqlRaw("select * from SystemTranslate").Include(a => a.SystemLanguage).OrderBy("Id", "desc").ToListAsync();

            //db.SystemLanguage.Include(a => a.SystemTranslates_LanguageId).ToList();
            //string year = "1400";
            //string month = "7";
            //string day = "31";

            //if (CultureInfo.CurrentCulture.Name.ToLower().Contains("en"))
            //{
            //    year = "2021";
            //    month = "8";
            //    day = "21";
            //}
            //var date = new DateTime();
            //bool isValid = false;
            //while (isValid == false)
            //    try
            //    {
            //        date = DateTime.Parse($"{year}/{month}/{day}");
            //        isValid = true;
            //    }
            //    catch (FormatException)
            //    {
            //        day = (Convert.ToInt32(day) - 1).ToString();
            //    }

            //var str = date.ToString("yyyy/MM/dd");
            //var finalString = $"{date.Year}/{date.Month}/{date.Day}";

            // SqlDataAccess sql = new();
            // var result = sql.GetDataReader("Select * From Message", null, System.Data.CommandType.Text);

            //while(result.Read())
            // {
            //     var a = result[0];
            //     var b = result[1];
            // }

            //var navs = await db.NavigationMap.Select(a => a.TreeId).ToListAsync();

            //foreach (var item in navs)
            //{
            //    var str = item.ToString();
            //}


            return View();
        }

        public IActionResult Sheet()
        {
            //var data = await db.SystemTranslate.AsNoTracking().Select(a => new
            //{
            //    a.Key,
            //    a.Value
            //}).ToListAsync();

            //var dataModel = new List<SheetCellDataModel>();
            //for (int i = 0; i < data.Count; i++)
            //{
            //    var key = data[i].Key;
            //    key = key == "" ? "---" : key;

            //    var value = data[i].Value;
            //    value = value == "" ? "---" : value;

            //    dataModel.AddRange(new List<SheetCellDataModel>
            //    {
            //        new SheetCellDataModel
            //        {
            //            c = 0,
            //            r = i,
            //            v = new SheetCellValueModel
            //            {
            //                v = key,
            //                m = key,
            //                ct = new SheetCellFormatModel
            //                {
            //                    fa = "General",
            //                    t = "g"
            //                }
            //            }
            //        },
            //        new SheetCellDataModel
            //        {
            //            c = 1,
            //            r = i,
            //            v = new SheetCellValueModel
            //            {
            //                v = value,
            //                m = value,
            //                ct = new SheetCellFormatModel
            //                {
            //                    fa = "General",
            //                    t = "g"
            //                }
            //            }
            //        }
            //    });
            //}

            return View();
        }
        //public class JsonProperty : Attribute
        //{
        //    public JsonProperty(string value)
        //    {
        //        this.Value = value;
        //    }

        //    public string Value { get; set; }
        //}







        public async Task<IActionResult> SheetData()
        {
            //maximun col width: 250px
            //maximum character in cell : 36
            var data = await db.SystemTranslate.AsNoTracking().Include(a => a.SystemLanguage).Select(a => new SystemTranslateSheetModel
            {
                CreateDateTime = a.CreateDateTime.ToString("yyyy/MM/dd", CultureInfo.CurrentCulture.DateTimeFormat),
                LastModifiedDate = a.LastModifiedDateTime.ToString("yyyy/MM/dd", CultureInfo.CurrentCulture.DateTimeFormat),
                Id = a.Id,
                Key = a.Key,
                Type = a.Type.ToString(),
                Value = a.Value,
                LanguageName = a.SystemLanguage.Name
            }).ToListAsync();

            string jsonData = _luckySheetService.MakeSheetData(data, new MakeSheetDataInputModel
            {
                SheetName = "System Translates",
                Index = 0,
                Order = 0
            });

            //SheetConfigColumnLengthModel MakeSheetColumnLengthData(List<(int columnIndex, int columnValue)> columnInfo)
            //{
            //    var sheetConfigColumnlenModel = new SheetConfigColumnLengthModel();
            //    var reflectedSheet = sheetConfigColumnlenModel.GetType();

            //    var typeExtender = new TypeExtender(reflectedSheet.Name, reflectedSheet);

            //    foreach (var t in columnInfo)
            //    {
            //        List<Tuple<Type, object[]>> a = new() { new Tuple<Type, object[]>(typeof(JsonPropertyAttribute), new object[] { t.columnIndex.ToString() }) };

            //        typeExtender.AddProperty($"columnlength{t.columnIndex}", typeof(int), attributesWithValues: a);
            //    }

            //    var returnedClass = typeExtender.FetchType();
            //    var obj = Activator.CreateInstance(returnedClass);

            //    foreach (var t in columnInfo)
            //        obj.GetType().GetProperty($"columnlength{t.columnIndex}").SetValue(obj, t.columnValue);

            //    return (SheetConfigColumnLengthModel)obj;
            //}

            //var dataModel = new SheetModel
            //{
            //    index = 0,
            //    order = 0,
            //    status = 1,
            //    name = "System Translates",
            //    filter_select = new SheetFilterSelectModel
            //    {
            //        column = new List<int> { 0, 6 },
            //        row = new List<int> { 0, data.Count }
            //    },
            //    frozen = new SheetFrozenConfigModel
            //    {
            //        type = "rangeRow",
            //        range = new SheetFrozenRangeConfigModel { row_focus = 0, column_focus = 6 }
            //    },
            //    config = new SheetConfigModel
            //    {
            //        columnlen = MakeSheetColumnLengthData(new List<(int columnIndex, int columnValue)>()
            //        {
            //            new(0,50),new(1,250), new(2, 250), new(3, 100), new(4, 100), new(5, 100), new(6, 100)
            //        })
            //    },
            //    celldata = new List<SheetCellDataModel>
            //    {
            //        new SheetCellDataModel
            //        {
            //            c = 0,
            //            r = 0,
            //            v = new SheetCellValueModel{
            //               v = _localizer["Id"],
            //               m = _localizer["Id"],
            //               bg = "#ccc",
            //               bl = 1,
            //               ct = new SheetCellFormatModel
            //                {
            //                    fa = "General",
            //                    t = "g"
            //                }
            //            }
            //        },
            //        new SheetCellDataModel
            //        {
            //            c = 1,
            //            r = 0,
            //            v = new SheetCellValueModel{
            //               v = _localizer["Key"],
            //               m = _localizer["Key"],
            //               bg = "#ccc",
            //               bl = 1,
            //               ct = new SheetCellFormatModel
            //                {
            //                    fa = "General",
            //                    t = "g"
            //                }
            //            }
            //        },
            //        new SheetCellDataModel
            //        {
            //            c = 2,
            //            r = 0,
            //            v = new SheetCellValueModel{
            //               v = _localizer["Value"],
            //               m = _localizer["Value"],
            //               bg = "#ccc",
            //               bl = 1,
            //               ct = new SheetCellFormatModel
            //                {
            //                    fa = "General",
            //                    t = "g"
            //                }
            //            }
            //        },
            //        new SheetCellDataModel
            //        {
            //            c = 3,
            //            r = 0,
            //            v = new SheetCellValueModel{
            //               v = _localizer["Create Date"],
            //               m = _localizer["Create Date"],
            //               bg = "#ccc",
            //               bl = 1,
            //               ct = new SheetCellFormatModel
            //                {
            //                    fa = "General",
            //                    t = "g"
            //                }
            //            }
            //        },
            //        new SheetCellDataModel
            //        {
            //            c = 4,
            //            r = 0,
            //            v = new SheetCellValueModel{
            //               v = _localizer["Modify Date"],
            //               m = _localizer["Modify Date"],
            //               bg = "#ccc",
            //               bl = 1,
            //               ct = new SheetCellFormatModel
            //                {
            //                    fa = "General",
            //                    t = "g"
            //                }
            //            }
            //        },
            //        new SheetCellDataModel
            //        {
            //            c = 5,
            //            r = 0,
            //            v = new SheetCellValueModel{
            //               v = _localizer["Language Name"],
            //               m = _localizer["Language Name"],
            //               bg = "#ccc",
            //               bl = 1,
            //               ct = new SheetCellFormatModel
            //                {
            //                    fa = "General",
            //                    t = "g"
            //                }
            //            }
            //        },
            //        new SheetCellDataModel
            //        {
            //            c = 6,
            //            r = 0,
            //            v = new SheetCellValueModel{
            //               v = _localizer["Type"],
            //               m = _localizer["Type"],
            //               bg = "#ccc",
            //               bl = 1,
            //               ct = new SheetCellFormatModel
            //                {
            //                    fa = "General",
            //                    t = "g"
            //                }
            //            }
            //        }
            //    }
            //};

            //var sheetCellFormatModel = new SheetCellFormatModel
            //{
            //    fa = "General",
            //    t = "g"
            //};
            //foreach (var item in data.AsParallel())
            //{
            //    int i = data.IndexOf(item);
            //    var key = item.Key;
            //    key = string.IsNullOrEmpty(key) ? "---" : key;

            //    var value = item.Value;
            //    value = string.IsNullOrEmpty(value) ? "---" : value;

            //    dataModel.celldata.AddRange(new List<SheetCellDataModel>
            //    {
            //        new SheetCellDataModel
            //        {
            //            c = 0,
            //            r = i+1,
            //            v = new SheetCellValueModel
            //            {
            //                v = item.Id.ToString(),
            //                m = item.Id.ToString(),
            //                ct = sheetCellFormatModel
            //            }
            //        },
            //        new SheetCellDataModel
            //        {
            //            c = 1,
            //            r = i+1,
            //            v = new SheetCellValueModel
            //            {
            //                v = key,
            //                m = key,
            //                tb = 2,
            //                ct = sheetCellFormatModel
            //            }
            //        },
            //        new SheetCellDataModel
            //        {
            //            c = 2,
            //            r = i+1,
            //            v = new SheetCellValueModel
            //            {
            //                v = value,
            //                m = value,
            //                tb = 2,
            //                ct = sheetCellFormatModel
            //            }
            //        },
            //        new SheetCellDataModel
            //        {
            //            c = 3,
            //            r = i+1,
            //            v = new SheetCellValueModel
            //            {
            //                v = item.CreateDateTime,
            //                m = item.CreateDateTime,
            //                ct = sheetCellFormatModel
            //            }
            //        },
            //        new SheetCellDataModel
            //        {
            //            c = 4,
            //            r = i+1,
            //            v = new SheetCellValueModel
            //            {
            //                v = item.LastModifiedDate,
            //                m = item.LastModifiedDate,
            //                ct = sheetCellFormatModel
            //            }
            //        },
            //        new SheetCellDataModel
            //        {
            //            c = 5,
            //            r = i+1,
            //            v = new SheetCellValueModel
            //            {
            //                v = item.LanguageName,
            //                m = item.LanguageName,
            //                ct = sheetCellFormatModel
            //            }
            //        },
            //        new SheetCellDataModel
            //        {
            //            c = 6,
            //            r = i+1,
            //            v = new SheetCellValueModel
            //            {
            //                v = item.Type,
            //                m = item.Type,
            //                ct = sheetCellFormatModel
            //            }
            //        }
            //    });
            //}

            return Content(jsonData);
            //return Json(dataModel);
        }

        [HttpPost]
        public async Task<IActionResult> GetSystemHelpByKey(string key, string type)
        {
            if (string.IsNullOrWhiteSpace(key))
                return BadRequest();

            var enumType = type switch
            {
                "dataAnnotations" => SystemTranslateTypes.DataAnnotations,
                _ => SystemTranslateTypes.ViewsAndContents,
            };

            long? currenLanguageId = await _systemLanguageService.GetLanguageIdByCultureName(culture);

            var item = await _systemHelpService.GetHelpByKey(key, currenLanguageId.Value, enumType);

            if (item == null)
                return NotFound();

            return PartialView("_SystemHelpModal", item);
        }

        [HttpPost]
        public PartialViewResult ShowNotificationModalByAjax(List<PresentationNotifierModel> messages)
        {
            return PartialView("_NotificationModal", messages);
        }

        [HttpPost]
        [ResponseCache(Duration = 600)]
        public JsonResult GetClientSideTranslates()
        {
            return Json(JsonConvert.DeserializeObject<List<ClientSideTranslatesVM>>(_distributedCache.GetString("ClientSideTranslates")).Where(a => a.LanguageName.Equals(culture)).ToList());
        }

        [AllowAnonymous]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create User Activity")]
        [ActionFunction("System Users Monitor")]
        public async Task<IActionResult> AddUserActivity(string pageId)
        {
            string cacheString = await _distributedCache.GetStringAsync(DistributedCacheIds.ActivityTracker.ToString());
            var referer = HttpContext.Request.Headers["Referer"].ToString();

            var controllerAction = referer.Replace($"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}/", "").Split('/', StringSplitOptions.RemoveEmptyEntries).ToList();
            if (controllerAction.Count == 0)
            {
                controllerAction.Add("Home");
                controllerAction.Add("Index");
            }
            else if (controllerAction.Count == 1)
                controllerAction.Add("Index");

            var model = new ActivityTrackingModel
            {
                IsActive = true,
                ClientPageId = pageId,
                SessionId = HttpContext.Session.Id,
                Controller = controllerAction[0],
                Action = controllerAction[1],
                FunctionName = "---",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                DeviceName = Dns.GetHostEntry(HttpContext.Connection.RemoteIpAddress).HostName
            };

            var cachedRouteData = _memoryCache.Get<List<SystemRouteWithFunctionModel>>(MemoryCacheIds.SecurityRouteWithFunction.ToString() + culture);
            var routeItem = cachedRouteData.Where(a => a.ActionName is not null && a.ControllerName is not null && a.ActionName.Equals(model.Action) && a.ControllerName.Equals(model.Controller)).SingleOrDefault();
            if (routeItem is not null)
                model.FunctionName = routeItem.TranslateValue;


            if (HttpContext.User.Identity.IsAuthenticated)
                model.UserId = _userManager.GetUserId(User);
            else
            {
                if (HttpContext.Request.Cookies.ContainsKey("Activity"))
                    model.UserId = HttpContext.Request.Cookies["Activity"];
                else
                {
                    model.UserId = DateTime.Now.Ticks.ToString();
                    HttpContext.Response.Cookies.Append("Activity", model.UserId, new CookieOptions
                    {
                        IsEssential = true,
                        SameSite = SameSiteMode.Strict,
                        Expires = DateTime.Now.AddYears(1)
                    });
                }
            }

            int count;
            if (cacheString is null)
            {
                count = 1;
                await _distributedCache.SetStringAsync
                    (DistributedCacheIds.ActivityTracker.ToString(),
                    JsonConvert.SerializeObject(new List<ActivityTrackingModel> { model }),
                    new DistributedCacheEntryOptions { SlidingExpiration = TimeSpan.FromHours(2) });
            }
            else
            {
                var cachedData = JsonConvert.DeserializeObject<List<ActivityTrackingModel>>(cacheString);

                foreach (var dataItem in cachedData.Where(a => a.UserId.Equals(model.UserId) && a.SessionId.Equals(model.SessionId)).ToList())
                    dataItem.IsActive = false;

                var item = cachedData.SingleOrDefault(a => a.UserId.Equals(model.UserId) && a.SessionId.Equals(model.SessionId) && a.Action.Equals(model.Action) && a.Controller.Equals(model.Controller) && a.ClientPageId.Equals(pageId));
                if (item == null)
                    cachedData.Add(model);
                else
                {
                    model.Id = item.Id;
                    item.DateTime = DateTime.Now;
                    item.IsActive = true;
                }

                count = cachedData.Count(a => a.UserId.Equals(model.UserId) && a.SessionId.Equals(model.SessionId));
                await _distributedCache.SetStringAsync
                    (DistributedCacheIds.ActivityTracker.ToString(),
                    JsonConvert.SerializeObject(cachedData),
                    new DistributedCacheEntryOptions { SlidingExpiration = TimeSpan.FromHours(2) });
            }

            //calling signalR add method
            string date = $"{model.DateTime:yyyy/MM/dd}<br />{model.DateTime:hh:mm:ss}";

            _memoryCache.TryGetValue($"{MemoryCacheIds.UserProfile}-{model.UserId}", out UserProfileModel userProfile);
            var parameterModel = new AddMonitorItemModel
            {
                Id = model.Id,
                UserId = model.UserId,
                SessionId = model.SessionId,
                Date = date,
                FunctionName = model.FunctionName,
                IpAddress = model.IpAddress,
                DeviceName = model.DeviceName,
                ItemCount = count,
                Path = $"/{model.Controller}/{model.Action}",
                Avatar = userProfile is null ? "" : userProfile.Avatar,
                Fullname = userProfile is null ? $"Browser-{model.UserId}" : userProfile.Firstname + " " + userProfile.Lastname
            };

            await _systemHub.Clients.Group("UsersMonitor").SendAsync("AddMonitorItem", parameterModel);

            await _systemHub.Clients.Group("UsersMonitor").SendAsync("AddMonitorDetailItem", model.Id, model.SessionId, $"/{model.Controller}/{model.Action}", model.FunctionName, date, model.IpAddress, model.DeviceName);

            return Ok();
        }

        [HttpPost]
        [AllowAnonymous]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Delete User Activity")]
        [ActionFunction("System Users Monitor")]
        public async Task<IActionResult> BeforeUnload(string pageId)
        {
            string userId = "";
            if (User.Identity.IsAuthenticated)
                userId = _userManager.GetUserId(User);
            else
                userId = HttpContext.Request.Cookies["Activity"];

            var referer = HttpContext.Request.Headers["Referer"].ToString().Replace($"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}/", "").Split('/', StringSplitOptions.RemoveEmptyEntries);

            string cacheString = await _distributedCache.GetStringAsync(DistributedCacheIds.ActivityTracker.ToString());
            if (cacheString is not null)
            {
                var cachedData = JsonConvert.DeserializeObject<List<ActivityTrackingModel>>(cacheString);

                var itemToRemove = cachedData.Where
                    (a => a.UserId.Equals(userId) && a.SessionId.Equals(HttpContext.Session.Id) && a.ClientPageId.Equals(pageId) &&
                    (referer.Length == 0 ? a.Controller.Equals("Home") && a.Action.Equals("Index") :
                    referer.Length == 1 ? a.Controller.Equals(referer[0]) && a.Action.Equals("Index") :
                    a.Controller.Equals(referer[0]) && a.Action.Equals(referer[1]))
                    ).OrderBy(a => a.DateTime).FirstOrDefault();

                if (itemToRemove != null)
                {
                    cachedData.Remove(itemToRemove);

                    var lastActiveItem = cachedData.Where(a => a.UserId.Equals(userId) && a.SessionId.Equals(HttpContext.Session.Id)).OrderByDescending(a => a.DateTime).FirstOrDefault();
                    if (lastActiveItem is not null)
                        lastActiveItem.IsActive = true;

                    await _distributedCache.SetStringAsync
                                   (DistributedCacheIds.ActivityTracker.ToString(),
                                   JsonConvert.SerializeObject(cachedData),
                                   new DistributedCacheEntryOptions { SlidingExpiration = TimeSpan.FromHours(2) });

                    if (lastActiveItem is null)
                        await _systemHub.Clients.Group("UsersMonitor").SendAsync("RemoveMonitorItem", itemToRemove.Id, "", "", "", "", 0);
                    else
                    {
                        string date = $"{lastActiveItem.DateTime:yyyy/MM/dd}<br />{lastActiveItem.DateTime:hh:mm:ss}";
                        await _systemHub.Clients.Group("UsersMonitor").SendAsync("RemoveMonitorItem", itemToRemove.Id, date, $"/{lastActiveItem.Controller}/{lastActiveItem.Action}", lastActiveItem.FunctionName, lastActiveItem.IpAddress, lastActiveItem.DeviceName,
                            cachedData.Count(a => a.UserId.Equals(itemToRemove.UserId) && a.SessionId.Equals(itemToRemove.SessionId)));
                    }

                    await _systemHub.Clients.Group("UsersMonitor").SendAsync("RemoveMonitorDetailItem", itemToRemove.Id);
                }
            }
            return Ok();
        }

        public IActionResult AccessDenied()
        {
            return StatusCode(403);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
