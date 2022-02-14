using MES.Application.Library.Enums;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Helpers
{
    public class AuthorizationRequirement : IAuthorizationRequirement { }

    public class PermissionHandler : AuthorizationHandler<AuthorizationRequirement>
    {
        private readonly IMemoryCache _memoryCache;

        public PermissionHandler(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AuthorizationRequirement requirement)
        {
            if (context.Resource is HttpContext httpContext)
            {
                var endpoint = httpContext.GetEndpoint();
                var actionDescriptor = endpoint.Metadata.GetMetadata<ControllerActionDescriptor>();
                string controller = actionDescriptor.ControllerName;
                string action = actionDescriptor.ActionName;
                IQueryCollection query = httpContext.Request.Query;
                string method = httpContext.Request.Method;

                bool isAuthenticated = context.User.Identity.IsAuthenticated;

                if (isAuthenticated)
                {

                    var permissionData = _memoryCache.Get<List<UserSecurityTreeModel>>($"{MemoryCacheIds.UserPermissionTree}-{context.User.Identity.Name}");

                    if (permissionData != null)
                    {
                        if (permissionData.Any(a => a.Action.Equals(action) && a.Controller.Equals(controller)))
                            context.Succeed(requirement);
                        else
                        {
                            //ToDo: The route must be checked to see if it is not successful in the route table

                            //temporary
                            if (action.Contains("_Read"))
                                context.Succeed(requirement);
                            //temporary
                        }
                    }
                }
            }
            else if (context.Resource is AuthorizationFilterContext filterContext)
            {
                context.Succeed(requirement);
            }

            return Task.FromResult(0);
        }
    }

    public class UserSecurityTreeModel
    {
        public string Controller { get; set; }
        public string Action { get; set; }
        public string Query { get; set; }
        public string Route { get; set; }
        public long RouteId { get; set; }
        public long FunctionId { get; set; }
        public SystemPermissionTypes AccessType { get; set; }
    }

    public static class BuildSecurityTree
    {
        private record PermissionType(long UserPermissionId, SystemPermissionTypes Type);

        /// <summary>
        /// This method build and cache security tree and navigation map per user
        /// </summary>
        /// <param name="db">Application db context instance object</param>
        /// <param name="userId">Current user id</param>
        /// <param name="memoryCache">ImemoryCache instance</param>
        /// <param name="navigationMapTypeId">Id of navigation map type</param>
        /// <returns>Void</returns>
        public static async Task Build(IMemoryCache memoryCache, long navigationMapTypeId, ApplicationDbContext db, string userId, string userName)
        {
            var userPermissions = await db.SystemSecurityUserPermissions.Include(a => a.Types_UserPermissionId).AsNoTracking().Where(a => a.UserId.Equals(userId) && a.FunctionId.HasValue).ToListAsync();

            var rolePermList = new List<PermissionType>();
            var userPermList = new List<PermissionType>();
            foreach (var item in userPermissions)
            {
                var itemArr = item.RolePermissionType.Split(',', StringSplitOptions.RemoveEmptyEntries);
                foreach (var i in itemArr)
                    rolePermList.Add(new PermissionType(item.Id, (SystemPermissionTypes)Convert.ToInt32(i)));


                foreach (var type in item.Types_UserPermissionId.Where(a => !a.Type.Equals(SystemPermissionTypes.NotSet)))
                    userPermList.Add(new PermissionType(type.UserPermissionId, type.Type));
            }

            var routes = await db.SystemSecurityRoutes.AsNoTracking().ToListAsync();
            var finalList = new List<UserSecurityTreeModel>();
            foreach (var userPermission in userPermissions)
            {
                var rolePerm = rolePermList.Where(a => a.UserPermissionId.Equals(userPermission.Id)).Select(a => a.Type).ToList();
                var userPerm = userPermList.Where(a => a.UserPermissionId.Equals(userPermission.Id)).Select(a => a.Type).ToList();

                var thisFunctionRoute = routes.Where(a => a.FunctionId.Equals(userPermission.FunctionId.Value)).ToList();

                if (userPerm.Any())
                    foreach (var perm in userPerm)
                        if (perm.Equals(SystemPermissionTypes.Full))
                            foreach (var route in thisFunctionRoute)
                                AddToFinalList(finalList, userPermission, route);
                        else
                        {
                            var route = thisFunctionRoute.SingleOrDefault(a => a.Type.Equals(perm));
                            if (route != null)
                                AddToFinalList(finalList, userPermission, route);
                        }
                else
                    foreach (var perm in rolePerm)
                        if (perm.Equals(SystemPermissionTypes.Full))
                            foreach (var route in thisFunctionRoute)
                                AddToFinalList(finalList, userPermission, route);
                        else
                        {
                            var route = thisFunctionRoute.SingleOrDefault(a => a.Type.Equals(perm));
                            if (route != null)
                                AddToFinalList(finalList, userPermission, route);
                        }
            }

            //handling navigation map
            int nodeLevel = 4;
            var navigationMap = await db.NavigationMap.AsNoTracking().Where(a => a.TypeId.Equals(navigationMapTypeId) && a.TreeId.GetLevel() <= nodeLevel).ToListAsync();

            foreach (var nav in navigationMap.Where(a => a.FunctionId.HasValue && a.Type.Equals(NavigationMapTypes.Function)).ToList())
            {
                var denyPermission = finalList.Any(a => a.AccessType.Equals(SystemPermissionTypes.Deny) && a.FunctionId.Equals(nav.FunctionId.Value));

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

            var finalNavigationMap = navigationMap.Select(a => new NavigationMapVM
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
            memoryCache.Set($"{MemoryCacheIds.UserPermissionTree}-{userName}", finalList, new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(20),
                Priority = CacheItemPriority.High,
            });

            memoryCache.Set($"{MemoryCacheIds.NavigationMap}-{userName}-{navigationMapTypeId}", finalNavigationMap, new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(20),
                Priority = CacheItemPriority.High,
            });
        }

        private static void AddToFinalList(List<UserSecurityTreeModel> finalList, SystemSecurityUserPermission userPermission, SystemRoute route)
        {
            finalList.Add(new UserSecurityTreeModel
            {
                AccessType = (SystemPermissionTypes)route.Type,
                Action = route.ActionName,
                Controller = route.ControllerName,
                Query = route.QueryString,
                Route = $"/{route.ControllerName}/{route.ActionName}/{route.QueryString}",
                RouteId = route.Id,
                FunctionId = userPermission.FunctionId.Value
            });
        }
    }
}
