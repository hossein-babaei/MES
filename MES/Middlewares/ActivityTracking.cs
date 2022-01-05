using Helpers;
using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using MES.Hubs;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MES.Mvc.Middlewares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class ActivityTracking
    {
        private readonly RequestDelegate _next;

        public ActivityTracking(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext, IHubContext<SystemHub> systemHub, IDistributedCache distributedCache, IMemoryCache memoryCache)
        {
            if (!httpContext.Request.IsAjaxRequest())
            {
                string cacheString = distributedCache.GetString(DistributedCacheIds.ActivityTracker.ToString());
                var path = httpContext.Request.Path;
                if (path.HasValue)
                {
                    if (!path.Value.ToString().ToLower().Contains("hub") &&
                        !path.Value.ToString().ToLower().Contains("map") &&
                        !path.Value.ToString().ToLower().Contains("js") &&
                        !path.Value.ToString().ToLower().Contains("css") &&
                        !path.Value.ToString().ToLower().Contains("error") &&
                        !path.Value.ToString().ToLower().Contains("beforeunload") &&
                        !path.Value.ToString().ToLower().Contains("httpstatuscodehandler"))
                    {
                        string[] controllerAction = new string[100];
                        int counter = 0;
                        foreach (var i in path.Value.Replace($"{httpContext.Request.Scheme}://{httpContext.Request.Host}/", "").Split('/', StringSplitOptions.RemoveEmptyEntries))
                        {
                            controllerAction[counter] = i;
                            counter++;
                        }
                        if (controllerAction[0] is null)
                        {
                            controllerAction[0] = "Home";
                            controllerAction[1] = "Index";
                        }
                        else if (controllerAction[1] is null)
                            controllerAction[1] = "Index";

                        var model = new ActivityTrackingModel
                        {
                            SessionId = httpContext.Session.Id,
                            Controller = controllerAction[0],
                            Action = controllerAction[1],
                            IpAddress = httpContext.Connection.RemoteIpAddress?.ToString(),
                            DeviceName = System.Net.Dns.GetHostEntry(httpContext.Connection.RemoteIpAddress).HostName
                        };

                        if (httpContext.User.Identity.IsAuthenticated)
                            model.UserId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
                        else
                        {
                            if (httpContext.Request.Cookies.ContainsKey("Activity"))
                                model.UserId = httpContext.Request.Cookies["Activity"];
                            else
                            {
                                model.UserId = DateTime.Now.Ticks.ToString();
                                httpContext.Response.Cookies.Append("Activity", model.UserId, new CookieOptions
                                {
                                    IsEssential = true,
                                    SameSite = SameSiteMode.Strict,
                                    Expires = DateTime.Now.AddYears(1)
                                });
                            }
                        }

                        if (cacheString is null)
                            distributedCache.SetString
                                (DistributedCacheIds.ActivityTracker.ToString(),
                                JsonConvert.SerializeObject(new List<ActivityTrackingModel> { model }),
                                new DistributedCacheEntryOptions { SlidingExpiration = TimeSpan.FromHours(2) });
                        else
                        {
                            var cachedData = JsonConvert.DeserializeObject<List<ActivityTrackingModel>>(cacheString);
                            cachedData.Add(model);
                            distributedCache.SetString
                                (DistributedCacheIds.ActivityTracker.ToString(),
                                JsonConvert.SerializeObject(cachedData),
                                new DistributedCacheEntryOptions { SlidingExpiration = TimeSpan.FromHours(2) });
                        }

                        //calling signalR add method
                        string date = $"{model.DateTime:yyyy/MM/dd}<br />{model.DateTime:hh:mm:ss}";

                        if (memoryCache.TryGetValue($"{MemoryCacheIds.UserProfile}-{model.UserId}", out UserProfileModel userProfile))
                        {
                            if (userProfile is null)
                                await systemHub.Clients.Group("UsersMonitor").SendAsync("AddMonitorItem", model.Id, model.UserId, model.SessionId, "", $"Browser-{model.UserId}", date, $"/{model.Controller}/{model.Action}", model.IpAddress, model.DeviceName);
                            else
                                await systemHub.Clients.Group("UsersMonitor").SendAsync("AddMonitorItem", model.Id, model.UserId, model.SessionId, userProfile.Avatar, userProfile.Firstname + " " + userProfile.Lastname, date, $"/{model.Controller}/{model.Action}", model.IpAddress, model.DeviceName);
                        }
                        else
                            await systemHub.Clients.Group("UsersMonitor").SendAsync("AddMonitorItem", model.Id, model.UserId, model.SessionId, "", $"Browser-{model.UserId}", date, $"/{model.Controller}/{model.Action}", model.IpAddress, model.DeviceName);
                    }

                    else if (path.Value.ToString().ToLower().Contains("beforeunload"))
                    {
                        await Task.Delay(600);
                        string userId = "";
                        if (httpContext.User.Identity.IsAuthenticated)
                            userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
                        else
                            userId = httpContext.Request.Cookies["Activity"];

                        var referer = httpContext.Request.Headers["Referer"].ToString().Replace($"{httpContext.Request.Scheme}://{httpContext.Request.Host}/", "").Split('/', StringSplitOptions.RemoveEmptyEntries);

                        if (cacheString is not null)
                        {
                            var cachedData = JsonConvert.DeserializeObject<List<ActivityTrackingModel>>(cacheString);

                            var itemToRemove = cachedData.Where
                                (a => a.UserId.Equals(userId) && a.SessionId.Equals(httpContext.Session.Id) &&
                                (referer.Length == 0 ? a.Controller.Equals("Home") && a.Action.Equals("Index") : a.Controller.Equals(referer[0]) && a.Action.Equals(referer[1]))
                                ).OrderBy(a => a.DateTime).FirstOrDefault();

                            if (itemToRemove != null)
                            {
                                cachedData.Remove(itemToRemove);

                                distributedCache.SetString
                                               (DistributedCacheIds.ActivityTracker.ToString(),
                                               JsonConvert.SerializeObject(cachedData),
                                               new DistributedCacheEntryOptions { SlidingExpiration = TimeSpan.FromHours(2) });

                                await systemHub.Clients.Group("UsersMonitor").SendAsync("RemoveMonitorItem", itemToRemove.Id);
                            }
                        }
                    }
                }
            }
            await _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class ActivityTrackingExtensions
    {
        public static IApplicationBuilder UseActivityTracking(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ActivityTracking>();
        }
    }
}
