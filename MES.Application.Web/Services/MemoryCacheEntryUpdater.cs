using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.Extensions;
using MES.Application.Library.Models;
using MES.Application.Web.Interfaces;
using MES.Application.Web.Security;
using MES.Application.ViewModels.System;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Web.Services
{
    public class MemoryCacheEntryUpdater : IMemoryCacheEntryUpdater
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ISystemUserService _systemUserService;
        private readonly ISystemRouteService _systemRouteService;
        private readonly ISystemNavigationMapService _systemNavigationMapService;
        private readonly ISystemNavigationMapTypeService _systemNavigationMapTypeService;
        private readonly ISystemSecurityUserPermissionService _systemSecurityUserPermissionService;
        private readonly ISystemFunctionModelService _systemFunctionModelService;

        public MemoryCacheEntryUpdater(IMemoryCache memoryCache, ISystemUserService systemUserService, ISystemRouteService systemRouteService, ISystemNavigationMapService systemNavigationMapService, ISystemNavigationMapTypeService systemNavigationMapTypeService, ISystemSecurityUserPermissionService systemSecurityUserPermissionService, ISystemFunctionModelService systemFunctionModelService)
        {
            _memoryCache = memoryCache;
            _systemUserService = systemUserService;
            _systemRouteService = systemRouteService;
            _systemNavigationMapService = systemNavigationMapService;
            _systemNavigationMapTypeService = systemNavigationMapTypeService;
            _systemSecurityUserPermissionService = systemSecurityUserPermissionService;
            _systemFunctionModelService = systemFunctionModelService;
        }

        public async Task UpdateNavigationMapTypeCache()
        {
            _memoryCache.Set(MemoryCacheIds.NavigationMapTypes.ToString(), await _systemNavigationMapTypeService.Get(), new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromHours(2),
                Priority = CacheItemPriority.High
            });
        }

        public async Task UpdateSecurityRouteWithFunctionCache(string languageName)
        {
            _memoryCache.Set(MemoryCacheIds.SecurityRouteWithFunction.ToString() + languageName, await _systemRouteService.SystemRouteWithFunction(languageName), new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromHours(2),
                Priority = CacheItemPriority.High
            });
        }

        public void RemoveUserNavigationMapCacheList(long navigationMapTypeId)
        {
            List<string> finalList = new();
            var cacheKeys = _memoryCache.CacheKeys(MemoryCacheIds.NavigationMap.ToString());
            foreach (string cacheKey in cacheKeys)
                if (cacheKey.Contains(navigationMapTypeId.ToString()))
                    finalList.Add(cacheKey);

            foreach (var cacheKey in finalList)
                _memoryCache.Remove(cacheKey);
        }

        public async Task UpdateUserProfileCache(string userId, string userName)
        {
            string cacheId = $"{MemoryCacheIds.UserProfile}-{userId}";

            if (_memoryCache.TryGetValue(cacheId, out UserProfileModel _))
                _memoryCache.Set(cacheId, await _systemUserService.GetUserProfileByName(userName), new MemoryCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromHours(2),
                    Priority = CacheItemPriority.High
                });
        }

        public async Task UpdateUserProfileListCache()
        {
            _memoryCache.Set(MemoryCacheIds.UserProfileList.ToString(), await _systemUserService.GetUserProfileList(), new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromHours(2),
                Priority = CacheItemPriority.High
            });
        }

        public async Task UpdateUserSecurityTree(string userId, string userName)
        {
            if (_memoryCache.TryGetValue($"{MemoryCacheIds.UserProfile}-{userId}", out UserProfileModel userProfile))
            {
                await BuildSecurityTree.Build(_memoryCache, _systemRouteService, _systemFunctionModelService, _systemSecurityUserPermissionService, userId, userName);

                string navigationMapTypeRowId = "";
                var navigationMapTypes = _memoryCache.Get<List<SystemNavigationMapTypeViewModel>>(MemoryCacheIds.NavigationMapTypes.ToString());

                if (string.IsNullOrWhiteSpace(userProfile.NavigationMapTypeRowId))
                    navigationMapTypeRowId = navigationMapTypes.FirstOrDefault(a => a.IsSystemic).RowId;
                else
                    navigationMapTypeRowId = userProfile.NavigationMapTypeRowId;

                var navigationMapTypeId = navigationMapTypes.Single(a => a.RowId.Equals(navigationMapTypeRowId)).Id;

                await BuildUserNavigationMap.Build(_memoryCache, _systemNavigationMapService, navigationMapTypeId, userName);
            }
        }

        public void RemoveUserNavigationMapCacheList()
        {
            foreach (var cacheKey in _memoryCache.CacheKeys(MemoryCacheIds.NavigationMap.ToString()))
                _memoryCache.Remove(cacheKey);
        }
    }
}
