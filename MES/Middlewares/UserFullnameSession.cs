using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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
    public class UserFullnameSession
    {
        private readonly RequestDelegate _next;

        public UserFullnameSession(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext, ISystemUserService systemUserService, IMemoryCache memoryCache, IDistributedCache distributedCache)
        {
            if (!memoryCache.TryGetValue(MemoryCacheIds.UserProfile.ToString(), out UserProfileModel memCache) ||
                distributedCache.GetString(DistributedCacheIds.UserProfile.ToString()) is null)
            {
                var u = httpContext.User;
                if (u.Identity.IsAuthenticated)
                {
                    string userName = httpContext.User.Identity.Name;
                    var userProfile = await systemUserService.GetUserProfileByName(userName);
                    memoryCache.Set(MemoryCacheIds.UserProfile.ToString(), userProfile, new MemoryCacheEntryOptions
                    {
                        SlidingExpiration = TimeSpan.FromHours(2),
                        Priority = CacheItemPriority.High
                    });

                    var cacheString = distributedCache.GetString(DistributedCacheIds.UserProfile.ToString());
                    if (cacheString is null)
                    {
                        await distributedCache.SetStringAsync(DistributedCacheIds.UserProfile.ToString(),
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
                        await distributedCache.SetStringAsync(DistributedCacheIds.UserProfile.ToString(), JsonConvert.SerializeObject(distCache),
                            new DistributedCacheEntryOptions
                            {
                                SlidingExpiration = TimeSpan.FromHours(2)
                            });
                    }
                }
            }

            await _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class UserFullnameSessionExtensions
    {
        public static IApplicationBuilder UseUserFullnameSession(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<UserFullnameSession>();
        }
    }
}
