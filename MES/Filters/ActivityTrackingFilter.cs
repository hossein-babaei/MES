using Helpers;
using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Security.Claims;

namespace MES.Mvc.Filters
{
    public class ActivityTrackingFilter : IActionFilter
    {
        private readonly IDistributedCache _distributedCache;

        public ActivityTrackingFilter(IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var httpCtx = context.HttpContext;

            if (!httpCtx.Request.IsAjaxRequest())
            {
                var routeValues = (ControllerActionDescriptor)context.ActionDescriptor;
                if (!routeValues.ActionName.Equals("BeforeUnload"))
                {
                    var model = new ActivityTrackingModel
                    {
                        Action = routeValues.ActionName,
                        Controller = routeValues.ControllerName,
                        IpAddress = httpCtx.Connection.RemoteIpAddress?.ToString(),
                        DeviceName = System.Net.Dns.GetHostEntry(httpCtx.Connection.RemoteIpAddress).HostName
                    };

                    if (context.HttpContext.User.Identity.IsAuthenticated)
                        model.UserId = httpCtx.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    else
                    {
                        if (httpCtx.Request.Cookies.ContainsKey("Activity"))
                            model.UserId = httpCtx.Request.Cookies["Activity"];
                        else
                        {
                            model.UserId = DateTime.Now.Ticks.ToString();
                            httpCtx.Response.Cookies.Append("Activity", model.UserId, new Microsoft.AspNetCore.Http.CookieOptions
                            {
                                IsEssential = true,
                                SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Strict,
                                Expires = DateTime.Now.AddYears(1)
                            });
                        }
                    }

                    string cacheString = _distributedCache.GetString(DistributedCacheIds.ActivityTracker.ToString());
                    if (cacheString is null)
                        _distributedCache.SetString
                            (DistributedCacheIds.ActivityTracker.ToString(),
                            JsonConvert.SerializeObject(new List<ActivityTrackingModel> { model }),
                            new DistributedCacheEntryOptions { SlidingExpiration = TimeSpan.FromHours(2) });
                    else
                    {
                        var cachedData = JsonConvert.DeserializeObject<List<ActivityTrackingModel>>(cacheString);
                        cachedData.Add(model);
                        _distributedCache.SetString
                            (DistributedCacheIds.ActivityTracker.ToString(),
                            JsonConvert.SerializeObject(cachedData),
                            new DistributedCacheEntryOptions { SlidingExpiration = TimeSpan.FromHours(2) });
                    }
                }
            }
        }
    }
}
