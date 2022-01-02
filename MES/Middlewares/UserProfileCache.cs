using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Middlewares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class UserProfileCache
    {
        private readonly RequestDelegate _next;
        private readonly IMemoryCache _memoryCache;
        private readonly IDistributedCache _distributedCache;

        public UserProfileCache(RequestDelegate next, IMemoryCache memoryCache, IDistributedCache distributedCache)
        {
            _next = next;
            _memoryCache = memoryCache;
            _distributedCache = distributedCache;
        }

        public async Task InvokeAsync(HttpContext httpContext, ISystemUserService systemUserService)
        {
            lock (this)
            {
                if (httpContext.Request.Path.HasValue)
                    if (!httpContext.Request.Path.Value.ToString().ToLower().Contains("hub") &&
                        !httpContext.Request.Path.Value.ToString().ToLower().Contains("beforeunload"))
                        if (!_memoryCache.TryGetValue(MemoryCacheIds.UserProfile.ToString(), out UserProfileModel memCache) ||
                            _distributedCache.GetString(DistributedCacheIds.UserProfile.ToString()) is null)
                        {
                            
                            var u = httpContext.User;
                            if (u.Identity.IsAuthenticated)
                            {
                                string userName = httpContext.User.Identity.Name;
                                var userProfile = systemUserService.GetUserProfileByName(userName).Result;
                                _memoryCache.Set(MemoryCacheIds.UserProfile.ToString(), userProfile, new MemoryCacheEntryOptions
                                {
                                    SlidingExpiration = TimeSpan.FromHours(2),
                                    Priority = CacheItemPriority.High
                                });

                                var cacheString = _distributedCache.GetString(DistributedCacheIds.UserProfile.ToString());
                                if (cacheString is null)
                                {
                                    _distributedCache.SetString(DistributedCacheIds.UserProfile.ToString(),
                                       JsonConvert.SerializeObject(new List<UserProfileModel> { userProfile }),
                                       new DistributedCacheEntryOptions
                                       {
                                           SlidingExpiration = TimeSpan.FromHours(2)
                                       });
                                }
                                else
                                {
                                    var distCache = JsonConvert.DeserializeObject<List<UserProfileModel>>(cacheString);
                                    var distItem = distCache.SingleOrDefault(a => a.Id.Equals(userProfile.Id));
                                    if (distItem is not null)
                                        distCache.Remove(distItem);

                                    distCache.Add(userProfile);
                                    _distributedCache.SetString(DistributedCacheIds.UserProfile.ToString(), JsonConvert.SerializeObject(distCache),
                                       new DistributedCacheEntryOptions
                                       {
                                           SlidingExpiration = TimeSpan.FromHours(2)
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
