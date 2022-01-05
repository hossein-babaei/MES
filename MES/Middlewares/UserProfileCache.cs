using Helpers;
using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Middlewares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class UserProfileCache
    {
        private readonly RequestDelegate _next;

        public UserProfileCache(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext, ISystemUserService systemUserService, IMemoryCache memoryCache)
        {
            lock (this)
            {
                if (httpContext.Request.Path.HasValue)
                    if (!httpContext.Request.IsAjaxRequest() &&
                        !httpContext.Request.Path.Value.ToString().ToLower().Contains("hub") &&
                        !httpContext.Request.Path.Value.ToString().ToLower().Contains("beforeunload"))
                    {
                        if (!httpContext.Session.Keys.Any())
                            httpContext.Session.SetString("SessionId", httpContext.Session.Id);

                        if (!memoryCache.TryGetValue(MemoryCacheIds.UserProfile.ToString(), out UserProfileModel memCache))
                        {
                            var u = httpContext.User;
                            if (u.Identity.IsAuthenticated)
                            {
                                string userName = httpContext.User.Identity.Name;
                                var userProfile = systemUserService.GetUserProfileByName(userName).Result;
                                memoryCache.Set($"{MemoryCacheIds.UserProfile}-{httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)}", userProfile, new MemoryCacheEntryOptions
                                {
                                    SlidingExpiration = TimeSpan.FromHours(2),
                                    Priority = CacheItemPriority.High
                                });
                            }
                        }
                    }
            }
            await _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class UserProfileCacheExtensions
    {
        public static IApplicationBuilder UseUserProfileCache(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<UserProfileCache>();
        }
    }
}
