using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using MES.Application.ViewModels.System;
using MES.Infra.Data.MongoClient.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using Serilog;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;

namespace MES.Mvc.Filters
{
    public class ActionLogFilter : IActionFilter
    {
        private readonly IMemoryCache _memoryCache;
        private readonly List<UserProfileModel> profiles;
        private readonly List<SystemRouteWithFunctionViewModel> routes;

        public ActionLogFilter(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
            profiles = _memoryCache.Get<List<UserProfileModel>>(MemoryCacheIds.UserProfileList.ToString());
            routes = _memoryCache.Get<List<SystemRouteWithFunctionViewModel>>(MemoryCacheIds.SecurityRouteWithFunction.ToString() + CultureInfo.CurrentCulture.Name);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            var httpContext = context.HttpContext;
            var routeValues = (ControllerActionDescriptor)context.ActionDescriptor;
            string controllerName = routeValues.ControllerName;
            string actionName = routeValues.ActionName;

            string userId = ExtractUserId(httpContext);

            if (!actionName.ToLower().Equals("beforeunload") && !actionName.ToLower().Equals("adduseractivity") && !actionName.ToLower().Equals("getclientsidetranslates"))
            {
                string userFullname = ExtractUserFullname(userId);
                var route = routes.FirstOrDefault(a => a.ActionName is not null && a.ControllerName is not null && a.ActionName.Equals(actionName) && a.ControllerName.Equals(controllerName));

                if (route is null)
                    Log.ForContext("EventType", (int)SystemLogEventType.ActionExecuted)
                        .ForContext("UserId", userId)
                        .ForContext("UserFullname", userFullname)
                        .Information("Request From [{@Method}][{@Path}] Has Been Completed.", httpContext.Request.Method, $"/{controllerName}/{actionName}");
                else
                    Log.ForContext("EventType", (int)SystemLogEventType.ActionExecuted)
                        .ForContext("UserId", userId)
                        .ForContext("UserFullname", userFullname)
                        .ForContext("FunctionId", route.FunctionId).ForContext("FunctionName", route.FunctionName)
                        .ForContext("SubModuleId", route.SubModuleId).ForContext("SubModuleName", route.SubModuleName)
                        .ForContext("ModuleId", route.ModuleId).ForContext("ModuleName", route.ModuleName)
                        .Information("Request From [{@Method}][{@Path}] ({@ActionDisplayName}) Has Been Completed.", httpContext.Request.Method, $"/{controllerName}/{actionName}", route.DisplayName);
            }
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var httpContext = context.HttpContext;
            var routeValues = (ControllerActionDescriptor)context.ActionDescriptor;
            string controllerName = routeValues.ControllerName;
            string actionName = routeValues.ActionName;

            string userId = ExtractUserId(httpContext);

            if (!actionName.ToLower().Equals("beforeunload") && !actionName.ToLower().Equals("adduseractivity") && !actionName.ToLower().Equals("getclientsidetranslates"))
            {
                var formFiles = new List<LogDetailFormFile>();
                if (httpContext.Request.HasFormContentType)
                    if (httpContext.Request.Form.Count > 0)
                    {
                        var form = httpContext.Request.Form;
                        //foreach (var item in form.Keys.Where(a => !a.Equals("__RequestVerificationToken")))
                        //    formData.Add(new LogDetailFormData(item, form[item].ToString().Replace("[", "").Replace("]", "")));

                        if (form.Files.Any())
                            foreach (var file in form.Files)
                                formFiles.Add(new LogDetailFormFile(file.FileName, file.Length, file.ContentType));
                    }

                string userFullname = ExtractUserFullname(userId);

                var route = routes.FirstOrDefault(a => a.ActionName is not null && a.ControllerName is not null && a.ActionName.Equals(actionName) && a.ControllerName.Equals(controllerName));
                if (route is null)
                    Log.ForContext("EventType", (int)SystemLogEventType.ActionExecuting)
                        .ForContext("UserId", userId)
                        .ForContext("UserFullname", userFullname)
                        .ForContext("FormFiles", formFiles, true)
                        .Information("Request From [{@Method}][{@Path}] Has Been Started.", httpContext.Request.Method, $"/{controllerName}/{actionName}");
                else
                    Log.ForContext("EventType", (int)SystemLogEventType.ActionExecuting)
                        .ForContext("UserId", userId)
                        .ForContext("UserFullname", userFullname)
                        .ForContext("FormFiles", formFiles, true)
                        .ForContext("FunctionId", route.FunctionId).ForContext("FunctionName", route.FunctionName)
                        .ForContext("SubModuleId", route.SubModuleId).ForContext("SubModuleName", route.SubModuleName)
                        .ForContext("ModuleId", route.ModuleId).ForContext("ModuleName", route.ModuleName)
                        .Information("Request From [{@Method}][{@Path}] ({@ActionDisplayName}) Has Been Started.", httpContext.Request.Method, $"/{controllerName}/{actionName}", route.DisplayName);
            }
        }

        private static string ExtractUserId(HttpContext httpContext)
        {
            string userId;
            if (httpContext.User.Identity.IsAuthenticated)
                userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            else
            {
                if (httpContext.Request.Cookies.ContainsKey("Activity"))
                    userId = httpContext.Request.Cookies["Activity"];
                else
                {
                    userId = DateTime.Now.Ticks.ToString();
                    httpContext.Response.Cookies.Append("Activity", userId, new CookieOptions
                    {
                        IsEssential = true,
                        SameSite = SameSiteMode.Strict,
                        Expires = DateTime.Now.AddYears(1)
                    });
                }
            }

            return userId;
        }

        private string ExtractUserFullname(string userId)
        {
            string userFullname = "Anonymous";
            var userProfile = profiles.SingleOrDefault(a => a.Id.Equals(userId));
            if (userProfile is not null)
                userFullname = userProfile.Firstname + " " + userProfile.Lastname;
            return userFullname;
        }
    }
}
