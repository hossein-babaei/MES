using Helpers;
using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using MES.Hubs;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Distributed;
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
        private readonly IHubContext<SystemHub> _systemHub;
        private readonly IDistributedCache _distributedCache;

        public ActivityTrackingFilter(IHubContext<SystemHub> systemHub, IDistributedCache distributedCache)
        {
            _systemHub = systemHub;
            _distributedCache = distributedCache;
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {

        }

        private ActivityTrackingModel model;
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
            var resultContext = await next();
            this.OnActionExecuted(resultContext);

            var httpCtx = context.HttpContext;
            if (!httpCtx.Request.IsAjaxRequest())
            {
                var routeValues = (ControllerActionDescriptor)context.ActionDescriptor;
                if (!routeValues.ActionName.Equals("BeforeUnload") && !routeValues.ActionName.Equals("HttpStatusCodeHandler"))
                {
                    _ = Task.Run(async () =>
                    {
                        await CallSignalRAdd(model.Id, model.UserId, model.DateTime, model.Controller, model.Action, model.IpAddress, model.DeviceName);
                    });
                }
            }

        }

        private async Task CallSignalRAdd(string id, string userId, DateTime dateTime, string controller, string action, string ipAddress, string deviceName)
        {
            await Task.Delay(1);

            string date = $"{dateTime.ToShortDateString()}<br />{dateTime.ToShortTimeString()}";
            var userProfileString = _distributedCache.GetString(DistributedCacheIds.UserProfile.ToString());
            if (userProfileString is not null)
            {
                var userProfileCache = JsonConvert.DeserializeObject<List<UserProfileModel>>(userProfileString);
                var userProfile = userProfileCache.SingleOrDefault(a => a.Id.Equals(userId));

                if (userProfile is null)
                    await _systemHub.Clients.Group("UsersMonitor").SendAsync("AddMonitorItem", id, "", $"Browser-{userId}", date, controller, action, ipAddress, deviceName);
                else
                    await _systemHub.Clients.Group("UsersMonitor").SendAsync("AddMonitorItem", id, userProfile.Avatar, userProfile.Firstname + " " + userProfile.Lastname, date, controller, action, ipAddress, deviceName);
            }
            else
                await _systemHub.Clients.Group("UsersMonitor").SendAsync("AddMonitorItem", id, "", $"Browser-{userId}", date, controller, action, ipAddress, deviceName);
        }

        private async Task CallSignalRRemove(string id)
        {
            await Task.Delay(1);
            await _systemHub.Clients.Group("UsersMonitor").SendAsync("RemoveMonitorItem", id);
        }
    }
}
