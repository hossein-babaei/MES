using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.ViewModels.System;
using MES.Application.Web.Security.Models;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Web.Security
{
    public static class BuildUserNavigationMap
    {
        public static async Task Build(IMemoryCache memoryCache, ISystemNavigationMapService systemNavigationMapService, long navigationMapTypeId, string userName)
        {
            var securityTree = memoryCache.Get<List<UserSecurityTreeModel>>($"{MemoryCacheIds.UserPermissionTree}-{userName}");
            int nodeLevel = 4;
            var navigationMap = await systemNavigationMapService.GetListByTypeId(navigationMapTypeId, nodeLevel);

            foreach (var nav in navigationMap.Where(a => a.FunctionId.HasValue && a.Type.Equals(NavigationMapTypes.Function)).ToList())
            {
                var denyPermission = securityTree.Any(a => a.AccessType.Equals(SystemPermissionTypes.Deny) && a.FunctionId.Equals(nav.FunctionId.Value));

                if (denyPermission)
                    navigationMap.Remove(nav);
            }

            while (nodeLevel > 0)
            {
                foreach (var nav in navigationMap.Where(a => a.TreeId.GetLevel() == nodeLevel && !a.FunctionId.HasValue && !a.Type.Equals(NavigationMapTypes.Function) && !a.Type.Equals(NavigationMapTypes.Url)).ToList())
                {
                    if (!navigationMap.Any(a => a.TreeId.GetAncestor(1) == nav.TreeId))
                        navigationMap.Remove(nav);
                }
                nodeLevel--;
            }

            var finalNavigationMap = navigationMap.Select(a => new SidebarNavigationMapViewModel
            {
                Id = a.Id,
                RowId = a.RowId,
                Icon = a.Icon,
                IsChild = a.IsChild,
                ParentId = a.ParentId,
                Sequence = a.Sequence,
                Title = a.Title,
                Type = a.Type,
                Url = a.Url,
                RouteId = a.RouteId
            }).ToList();

            //set to cache
            memoryCache.Set($"{MemoryCacheIds.NavigationMap}-{userName}-{navigationMapTypeId}", finalNavigationMap, new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(20),
                Priority = CacheItemPriority.High,
            });
        }
    }
}
