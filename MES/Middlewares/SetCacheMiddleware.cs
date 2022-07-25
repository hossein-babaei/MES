using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.Extensions;
using MES.Application.Library.Models;
using MES.Application.Library.StaticContents;
using MES.Application.Web.Security;
using MES.Application.ViewModels.System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using MES.Application.Web.Extensions;

namespace MES.Mvc.Middlewares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class SetCacheMiddleware
    {
        private readonly RequestDelegate _next;

        public SetCacheMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(
            HttpContext httpContext,
            IMemoryCache memoryCache,
            ISystemRouteService systemRoute,
            IDistributedCache distributedCache,
            ISystemTranslateService translateService,
            ISystemModelService systemModelService,
            ISystemNavigationMapService systemNavigationMapService,
            ISystemNavigationMapTypeService systemNavigationMapTypeService,
            ISystemEnumService systemEnumService,
            ISystemUserService systemUserService,
            ISystemSearchModelService systemSearchModelService,
            ISystemRouteService systemRouteService,
            ISystemSecurityUserPermissionService systemSecurityUserPermissionService,
            ISystemFunctionModelService systemFunctionModelService)
        {
            //getting all cache keys
            var cacheKeys = memoryCache.CacheKeys();

            //clientside cache
            var clientSideTranslateCache = distributedCache.Get(DistributedCacheIds.ClientSideTranslates.ToString());
            if (clientSideTranslateCache is null)
            {
                var keyList = ClientSideTranslateKeyList.Get();
                var data = JsonConvert.SerializeObject(await translateService.GetClientSideTranslates(keyList));

                distributedCache.SetString(DistributedCacheIds.ClientSideTranslates.ToString(), data, new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(600)
                });
            }

            //models cache
            var modelsCache = distributedCache.GetString(DistributedCacheIds.SystemModels.ToString());
            if (modelsCache is null)
            {
                var data = JsonConvert.SerializeObject(await systemModelService.GetModelWithPropertiesForCache());

                distributedCache.SetString(DistributedCacheIds.SystemModels.ToString(), data, new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(600)
                });
            }

            //search models cache
            if (!cacheKeys.Contains(MemoryCacheIds.SystemSearchModel.ToString()))
            {
                memoryCache.Set(MemoryCacheIds.SystemSearchModel.ToString(), await systemSearchModelService.GetModelWithPropertiesForCache(), new MemoryCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromHours(2),
                    Priority = CacheItemPriority.High
                });
            }

            //enums cache
            var enumsCache = distributedCache.GetString(DistributedCacheIds.SystemEnums.ToString());
            if (enumsCache is null)
            {
                var data = JsonConvert.SerializeObject(await systemEnumService.EnumWithValueCollection());

                distributedCache.SetString(DistributedCacheIds.SystemEnums.ToString(), data, new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(600)
                });
            }

            //security routes with functions, submodules and modules cache
            string languageName = CultureInfo.CurrentCulture.Name;
            if (!cacheKeys.Contains(MemoryCacheIds.SecurityRouteWithFunction.ToString() + languageName))
            {
                memoryCache.Set(MemoryCacheIds.SecurityRouteWithFunction.ToString() + languageName, await systemRoute.SystemRouteWithFunction(languageName), new MemoryCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromHours(2),
                    Priority = CacheItemPriority.High
                });
            }

            //user profile cache
            bool userIsAuthenticated = httpContext.User.Identity.IsAuthenticated;

            if (httpContext.Request.Path.HasValue)
                if (!httpContext.Request.IsAjaxRequest() &&
                    !httpContext.Request.Path.Value.ToString().ToLower().Contains("hub") &&
                    !httpContext.Request.Path.Value.ToString().ToLower().Contains("beforeunload"))
                {
                    if (!httpContext.Session.Keys.Any())
                        httpContext.Session.SetString("SessionId", httpContext.Session.Id);

                    if (!cacheKeys.Contains($"{MemoryCacheIds.UserProfile}-{httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)}"))
                    {
                        if (userIsAuthenticated)
                        {
                            string userName = httpContext.User.Identity.Name;
                            var userProfile = await systemUserService.GetUserProfileByName(userName);
                            memoryCache.Set($"{MemoryCacheIds.UserProfile}-{httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)}", userProfile, new MemoryCacheEntryOptions
                            {
                                SlidingExpiration = TimeSpan.FromHours(2),
                                Priority = CacheItemPriority.High
                            });
                        }
                    }
                }

            //user profile list cache
            if (!cacheKeys.Contains(MemoryCacheIds.UserProfileList.ToString()))
            {
                memoryCache.Set(MemoryCacheIds.UserProfileList.ToString(), await systemUserService.GetUserProfileList(), new MemoryCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromHours(2),
                    Priority = CacheItemPriority.High
                });
            }

            //NavigationMap Type cache
            if (!cacheKeys.Contains(MemoryCacheIds.NavigationMapTypes.ToString()))
            {
                memoryCache.Set(MemoryCacheIds.NavigationMapTypes.ToString(), await systemNavigationMapTypeService.Get(), new MemoryCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromHours(2),
                    Priority = CacheItemPriority.High
                });
            }

            if (userIsAuthenticated)
            {
                string userName = httpContext.User.Identity.Name;
                //User Security Tree
                if (!memoryCache.TryGetValue($"{MemoryCacheIds.UserPermissionTree}-{userName}", out List<UserSecurityTreeModel> securityTree)
                    || !cacheKeys.Contains($"{MemoryCacheIds.UserPermissionModels}-{userName}"))
                {
                    await BuildSecurityTree.Build(memoryCache, systemRouteService, systemFunctionModelService, systemSecurityUserPermissionService,
                        httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier), userName);
                }

                //User Navigation Map
                string navigationMapTypeRowId = "";
                var navigationMapTypes = memoryCache.Get<List<SystemNavigationMapTypeViewModel>>(MemoryCacheIds.NavigationMapTypes.ToString());
                var userProfile = memoryCache.Get<UserProfileModel>($"{MemoryCacheIds.UserProfile}-{httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)}");

                if (string.IsNullOrWhiteSpace(userProfile.NavigationMapTypeRowId))
                    navigationMapTypeRowId = navigationMapTypes.FirstOrDefault(a => a.IsSystemic).RowId;
                else
                    navigationMapTypeRowId = userProfile.NavigationMapTypeRowId;

                var navigationMapTypeId = navigationMapTypes.Single(a => a.RowId.Equals(navigationMapTypeRowId)).Id;

                if (!cacheKeys.Contains($"{MemoryCacheIds.NavigationMap}-{userName}-{navigationMapTypeId}"))
                    await BuildUserNavigationMap.Build(memoryCache, systemNavigationMapService, navigationMapTypeId, userName);
            }

            await _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class SetCacheMiddlewareExtensions
    {
        public static IApplicationBuilder UseSetCacheMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SetCacheMiddleware>();
        }
    }
}
