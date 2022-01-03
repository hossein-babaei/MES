using Helpers;
using MES.Application.Library.Enums;
using MES.Application.Library.Extensions;
using MES.Application.Library.Models;
using MES.Hubs;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MES.Mvc.Filters
{
    public class ActivityTrackingFilter : IActionFilter, IAsyncActionFilter
    {
        private ActivityTrackingModel model;
        private readonly IHubContext<SystemHub> _systemHub;
        private readonly IMemoryCache _memoryCache;
        private readonly IDistributedCache _distributedCache;

        public ActivityTrackingFilter(IHubContext<SystemHub> systemHub, IMemoryCache memoryCache, IDistributedCache distributedCache)
        {
            _systemHub = systemHub;
            _memoryCache = memoryCache;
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
                    model = new ActivityTrackingModel
                    {
                        SessionId = httpCtx.Session.Id,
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

        //public delegate void Action();
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {

            this.OnActionExecuting(context);

            var routeValues = (ControllerActionDescriptor)context.ActionDescriptor;
            if (!routeValues.ActionName.Equals("BeforeUnload"))
                await Task.Delay(600);

            var resultContext = await next();
            this.OnActionExecuted(resultContext);

            //var cacheEntries = _memoryCache.CacheEntries();

            var httpCtx = context.HttpContext;
            if (!httpCtx.Request.IsAjaxRequest())
            {
               
                if (!routeValues.ActionName.Equals("BeforeUnload") && !routeValues.ActionName.Equals("HttpStatusCodeHandler"))
                {
                    _ = Task.Run(async () =>
                    {
                        await CallSignalRAdd();
                    });
                }
            }

        }

        private async Task CallSignalRAdd()
        {
            await Task.Delay(1);

            string date = $"{model.DateTime.ToShortDateString()}<br />{model.DateTime.ToShortTimeString()}";

            if (_memoryCache.TryGetValue($"{MemoryCacheIds.UserProfile}-{model.UserId}", out UserProfileModel userProfile))
            {
                if (userProfile is null)
                    await _systemHub.Clients.Group("UsersMonitor").SendAsync("AddMonitorItem", model.Id, "", $"Browser-{model.UserId}", date, model.Controller, model.Action, model.IpAddress, model.DeviceName);
                else
                    await _systemHub.Clients.Group("UsersMonitor").SendAsync("AddMonitorItem", model.Id, userProfile.Avatar, userProfile.Firstname + " " + userProfile.Lastname, date, model.Controller, model.Action, model.IpAddress, model.DeviceName);
            }
            else
                await _systemHub.Clients.Group("UsersMonitor").SendAsync("AddMonitorItem", model.Id, "", $"Browser-{model.UserId}", date, model.Controller, model.Action, model.IpAddress, model.DeviceName);
        }

        private async Task CallSignalRRemove(string id)
        {
            await Task.Delay(1);
            await _systemHub.Clients.Group("UsersMonitor").SendAsync("RemoveMonitorItem", id);
        }
    }
}
