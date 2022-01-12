using MES.Application.Library.Enums;
using MES.Application.ViewModels.System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using Serilog;
using Serilog.Context;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MES.Mvc.Filters
{
    public class ActionLogFilter : IActionFilter
    {
        private List<SystemRouteWithFunctionViewModel> routes = new();

        private readonly IMemoryCache _memoryCache;

        public ActionLogFilter(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
            routes = _memoryCache.Get<List<SystemRouteWithFunctionViewModel>>(MemoryCacheIds.SecurityRouteWithFunction.ToString() + CultureInfo.CurrentCulture.Name);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            var httpContext = context.HttpContext;
            var routeValues = (ControllerActionDescriptor)context.ActionDescriptor;
            string controllerName = routeValues.ControllerName;
            string actionName = routeValues.ActionName;

            if (!actionName.ToLower().Equals("beforeunload") && !actionName.ToLower().Equals("adduseractivity") && !actionName.ToLower().Equals("getclientsidetranslates"))
            {
                var route = routes.FirstOrDefault(a => a.ActionName.Equals(actionName) && a.ControllerName.Equals(controllerName));

                if (route is null)
                    Log.Information("Request [{0}] From [{1}][{2}] Has Been Completed.", routeValues.Id, httpContext.Request.Method, httpContext.Request.Path);
                else
                    Log.Information("Request [{0}] From [{1}][{2}] ({3}) Has Been Completed.", routeValues.Id, httpContext.Request.Method, httpContext.Request.Path, route.DisplayName);
            }
        }

        public void OnActionExecuting(ActionExecutingContext context)
         {
            var httpContext = context.HttpContext;
            var routeValues = (ControllerActionDescriptor)context.ActionDescriptor;
            string controllerName = routeValues.ControllerName;
            string actionName = routeValues.ActionName;

            string userId;
            if (httpContext.User.Identity.IsAuthenticated)
                userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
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

            if (!actionName.ToLower().Equals("beforeunload") && !actionName.ToLower().Equals("adduseractivity") && !actionName.ToLower().Equals("getclientsidetranslates"))
            {
                using (LogContext.PushProperty("ActionName", null))
                {
                    if (httpContext.Request.HasFormContentType)
                        if (httpContext.Request.Form.Count > 0)
                        {
                            var form = httpContext.Request.Form;
                            foreach (var item in form.Keys.Where(a => !a.Equals("__RequestVerificationToken")))
                                Log.Information("Request [{0}] Has Form Data => [{1}]={2}", routeValues.Id, item, form[item]);

                            if (form.Files.Any())
                                foreach (var file in form.Files)
                                    Log.Information("Request [{0}] Has Form File => [Name = {1}] [Content Type = {2}] [Size = {3}]", routeValues.Id, file.FileName, file.ContentType, file.Length);
                        }

                    var route = routes.FirstOrDefault(a => a.ActionName.Equals(actionName) && a.ControllerName.Equals(controllerName));
                    if (route is null)
                        Log.Information("Request [{0}] From [{1}][{2}] Has Been Started.", routeValues.Id, httpContext.Request.Method, httpContext.Request.Path);
                    else
                        Log.Information("Request [{0}] From [{1}][{2}] ({3}) Has Been Started.", routeValues.Id, httpContext.Request.Method, httpContext.Request.Path, route.DisplayName);
                }
            }
        }
    }
}
