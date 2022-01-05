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
        private string itemToRemoveId = "";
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
            lock (this)
            {
                var httpCtx = context.HttpContext;

                if (!httpCtx.Request.IsAjaxRequest())
                {
                    string cacheString = _distributedCache.GetString(DistributedCacheIds.ActivityTracker.ToString());
                    var routeValues = (ControllerActionDescriptor)context.ActionDescriptor;
                    if (!routeValues.ActionName.Equals("BeforeUnload") && !routeValues.ActionName.Equals("HttpStatusCodeHandler"))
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
                    else if (routeValues.ActionName.Equals("BeforeUnload"))
                    {
                        string userId = "";
                        if (context.HttpContext.User.Identity.IsAuthenticated)
                            userId = httpCtx.User.FindFirstValue(ClaimTypes.NameIdentifier);
                        else
                            userId = httpCtx.Request.Cookies["Activity"];

                        var referer = httpCtx.Request.Headers["Referer"].ToString().Replace($"{httpCtx.Request.Scheme}://{httpCtx.Request.Host}/", "").Split('/', StringSplitOptions.RemoveEmptyEntries);

                        if (cacheString is not null)
                        {
                            var cachedData = JsonConvert.DeserializeObject<List<ActivityTrackingModel>>(cacheString);

                            var itemToRemove = cachedData.Where
                                (a => a.UserId.Equals(userId) && a.SessionId.Equals(httpCtx.Session.Id) &&
                                (referer.Length == 0 ? a.Controller.Equals("Home") && a.Action.Equals("Index") : a.Controller.Equals(referer[0]) && a.Action.Equals(referer[1]))
                                ).OrderBy(a => a.DateTime).FirstOrDefault();

                            if (itemToRemove != null)
                            {
                                cachedData.Remove(itemToRemove);

                                _distributedCache.SetString
                                               (DistributedCacheIds.ActivityTracker.ToString(),
                                               JsonConvert.SerializeObject(cachedData),
                                               new DistributedCacheEntryOptions { SlidingExpiration = TimeSpan.FromHours(2) });

                                itemToRemoveId = itemToRemove.Id;
                            }
                        }
                    }
                }
            }
            //var httpCtx = context.HttpContext;
            //if (!httpCtx.Request.IsAjaxRequest())
            //{
            //    string cacheString = _distributedCache.GetString(DistributedCacheIds.ActivityTracker.ToString());
            //    var routeValues = (ControllerActionDescriptor)context.ActionDescriptor;
            //    if (routeValues.ActionName.Equals("BeforeUnload"))
            //    {
            //        string userId = "";
            //        if (context.HttpContext.User.Identity.IsAuthenticated)
            //            userId = httpCtx.User.FindFirstValue(ClaimTypes.NameIdentifier);
            //        else
            //            userId = httpCtx.Request.Cookies["Activity"];

            //        var referer = httpCtx.Request.Headers["Referer"].ToString().Replace($"{httpCtx.Request.Scheme}://{httpCtx.Request.Host}/", "").Split('/', StringSplitOptions.RemoveEmptyEntries);

            //        if (cacheString is not null)
            //        {
            //            var cachedData = JsonConvert.DeserializeObject<List<ActivityTrackingModel>>(cacheString);

            //            var itemToRemove = cachedData.Where
            //                (a => a.UserId.Equals(userId) && a.SessionId.Equals(httpCtx.Session.Id) &&
            //                (referer.Length == 0 ? a.Controller.Equals("Home") && a.Action.Equals("Index") : a.Controller.Equals(referer[0]) && a.Action.Equals(referer[1]))
            //                ).OrderBy(a => a.DateTime).FirstOrDefault();

            //            if (itemToRemove != null)
            //            {
            //                cachedData.Remove(itemToRemove);

            //                _distributedCache.SetString
            //                               (DistributedCacheIds.ActivityTracker.ToString(),
            //                               JsonConvert.SerializeObject(cachedData),
            //                               new DistributedCacheEntryOptions { SlidingExpiration = TimeSpan.FromHours(2) });

            //                itemToRemoveId = itemToRemove.Id;
            //            }
            //        }
            //    }
            //}
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {

        }

        public  Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            this.OnActionExecuting(context);

            var routeValues = (ControllerActionDescriptor)context.ActionDescriptor;
            //if (!routeValues.ActionName.Equals("BeforeUnload"))
            //    await Task.Delay(600);

            var resultContext =  next().Result;
            this.OnActionExecuted(resultContext);

            var httpCtx = context.HttpContext;
            if (!httpCtx.Request.IsAjaxRequest())
            {
                //if (!routeValues.ActionName.Equals("BeforeUnload") && !routeValues.ActionName.Equals("HttpStatusCodeHandler"))
                //    _ = Task.Run(async () =>
                //    {
                //        await CallSignalRAdd();
                //    });
                //else if (routeValues.ActionName.Equals("BeforeUnload"))
                //    _ = Task.Run(async () =>
                //    {
                //        await CallSignalRRemove();
                //    });
            }
            return Task.FromResult(next().Result);
        }

        private async Task CallSignalRAdd()
        {
            string date = $"{model.DateTime:yyyy/MM/dd}<br />{model.DateTime:hh:mm:ss}";

            if (_memoryCache.TryGetValue($"{MemoryCacheIds.UserProfile}-{model.UserId}", out UserProfileModel userProfile))
            {
                if (userProfile is null)
                    await _systemHub.Clients.Group("UsersMonitor").SendAsync("AddMonitorItem", model.Id, model.UserId, model.SessionId, "", $"Browser-{model.UserId}", date, $"/{model.Controller}/{model.Action}", model.IpAddress, model.DeviceName);
                else
                    await _systemHub.Clients.Group("UsersMonitor").SendAsync("AddMonitorItem", model.Id, model.UserId, model.SessionId, userProfile.Avatar, userProfile.Firstname + " " + userProfile.Lastname, date, $"/{model.Controller}/{model.Action}", model.IpAddress, model.DeviceName);
            }
            else
                await _systemHub.Clients.Group("UsersMonitor").SendAsync("AddMonitorItem", model.Id, model.UserId, model.SessionId, "", $"Browser-{model.UserId}", date, $"/{model.Controller}/{model.Action}", model.IpAddress, model.DeviceName);
        }

        private async Task CallSignalRRemove()
        {
            await _systemHub.Clients.Group("UsersMonitor").SendAsync("RemoveMonitorItem", itemToRemoveId);
        }
    }
}
