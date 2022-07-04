using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using MES.Application.ViewModels.System;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Web.Security
{
    public static class BuildSecurityTree
    {
        private record PermissionType(long UserPermissionId, SystemPermissionTypes Type);

        /// <summary>
        /// This method build and cache security tree and navigation map per user
        /// </summary>
        /// <param name="memoryCache">ImemoryCache instance</param>
        /// <param name="navigationMapTypeId">Id of navigation map type</param>
        /// <param name="systemRouteService"></param>
        /// <param name="systemNavigationMapService"></param>
        /// <param name="systemSecurityUserPermissionService"></param>
        /// <param name="userId">Current user id</param>
        /// <param name="userName"></param>
        /// <returns>void</returns>
        public static async Task Build(IMemoryCache memoryCache, ISystemRouteService systemRouteService, ISystemFunctionModelService systemFunctionModelService, ISystemSecurityUserPermissionService systemSecurityUserPermissionService, string userId, string userName)
        {
            var userPermissions = await systemSecurityUserPermissionService.GetUserPermissionsForBuildSecurityTree(userId);

            var rolePermList = new List<PermissionType>();
            var userPermList = new List<PermissionType>();
            foreach (var item in userPermissions)
            {
                var itemArr = item.RolePermissionType.Split(',', StringSplitOptions.RemoveEmptyEntries);
                foreach (var i in itemArr)
                    rolePermList.Add(new PermissionType(item.Id, (SystemPermissionTypes)Convert.ToInt32(i)));


                foreach (var type in item.Types.Where(a => !a.Equals(SystemPermissionTypes.NotSet)))
                    userPermList.Add(new PermissionType(item.Id, type));
            }

            var routes = await systemRouteService.GetSystemRouteWithFunctionName();
            var models = await systemFunctionModelService.SystemFunctionModelWithModelViews();

            var finalRouteFunctionList = new List<UserSecurityTreeModel>();
            var modelAndPropertiesList = new List<UserSecurityTreeModelModel>();
            foreach (var userPermission in userPermissions)
            {
                var rolePerm = rolePermList.Where(a => a.UserPermissionId.Equals(userPermission.Id)).Select(a => a.Type).ToList();
                var userPerm = userPermList.Where(a => a.UserPermissionId.Equals(userPermission.Id)).Select(a => a.Type).ToList();

                if (userPermission.FunctionId.HasValue)
                {
                    var thisFunctionRoute = routes.Where(a => a.FunctionId.Equals(userPermission.FunctionId.Value)).ToList();

                    if (userPerm.Any())
                        foreach (var perm in userPerm)
                            if (perm.Equals(SystemPermissionTypes.Full))
                                foreach (var route in thisFunctionRoute)
                                    AddToFinalList(finalRouteFunctionList, userPermission.FunctionId.Value, route);
                            else
                            {
                                var route = thisFunctionRoute.SingleOrDefault(a => a.Type.Equals(perm));
                                if (route != null)
                                    AddToFinalList(finalRouteFunctionList, userPermission.FunctionId.Value, route);
                            }
                    else
                        foreach (var perm in rolePerm)
                            if (perm.Equals(SystemPermissionTypes.Full))
                                foreach (var route in thisFunctionRoute)
                                    AddToFinalList(finalRouteFunctionList, userPermission.FunctionId.Value, route);
                            else
                            {
                                var route = thisFunctionRoute.SingleOrDefault(a => a.Type.Equals(perm));
                                if (route != null)
                                    AddToFinalList(finalRouteFunctionList, userPermission.FunctionId.Value, route);
                            }
                }
                else if (userPermission.ModelId.HasValue)
                {
                    var parent = userPermissions.Single(a => a.Id.Equals(userPermission.ParentId.Value));
                    var model = models.SingleOrDefault(a => a.FunctionId.Equals(parent.FunctionId.Value) && a.ModelId.Equals(userPermission.ModelId.Value));

                    if (userPerm.Any())
                    {
                        var treeModel = new UserSecurityTreeModelModel
                        {
                            FunctionId = model.FunctionId,
                            FunctionName = routes.FirstOrDefault(a => a.FunctionId.Equals(parent.FunctionId.Value)).FunctionName,
                            ModelId = model.ModelId,
                            ModelName = model.ModelName,
                            AccessType = userPerm.First(),
                            UserSecurityTreeModelPropertyModels = new List<UserSecurityTreeModelPropertyModel>()
                        };
                        foreach (var item in model.Properties)
                        {
                            treeModel.UserSecurityTreeModelPropertyModels.Add(new UserSecurityTreeModelPropertyModel
                            {
                                AccessType = userPermissions.Any(a => a.ParentId.Equals(userPermission.Id) && a.ModelPropertyId.HasValue && a.ModelPropertyId.Value.Equals(item.Id)) ?
                                    userPermissions.Single(a => a.ParentId.Equals(userPermission.Id) && a.ModelPropertyId.HasValue && a.ModelPropertyId.Value.Equals(item.Id)).Types.First() : SystemPermissionTypes.Deny,
                                ModelId = model.ModelId,
                                ModelPropertyId = item.Id,
                                PropertyName = item.Name
                            });
                        }
                        modelAndPropertiesList.Add(treeModel);
                    }
                    else
                        foreach (var perm in rolePerm)
                            modelAndPropertiesList.Add(new UserSecurityTreeModelModel
                            {
                                FunctionId = model.FunctionId,
                                ModelId = model.ModelId,
                                AccessType = perm,
                                UserSecurityTreeModelPropertyModels = new List<UserSecurityTreeModelPropertyModel>()
                            });
                }
                //else if (userPermission.ModelPropertyId.HasValue)
                //{
                //    var parent = userPermissions.Single(a => a.Id.Equals(userPermission.ParentId.Value));
                //    var property = modelProperties.SingleOrDefault(a => a.SystemModelId.Equals(parent.ModelId.Value) && a.Id.Equals(userPermission.ModelPropertyId.Value));
                //}
            }

            //set to cache
            memoryCache.Set($"{MemoryCacheIds.UserPermissionTree}-{userName}", finalRouteFunctionList, new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(20),
                Priority = CacheItemPriority.High,
            });

            memoryCache.Set($"{MemoryCacheIds.UserPermissionModels}-{userName}", modelAndPropertiesList, new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(20),
                Priority = CacheItemPriority.High,
            });
        }

        private static void AddToFinalList(List<UserSecurityTreeModel> finalList, long functionId, SystemRouteWithFunctionViewModel route)
        {
            finalList.Add(new UserSecurityTreeModel
            {
                AccessType = (SystemPermissionTypes)route.Type,
                Action = route.ActionName,
                Controller = route.ControllerName,
                Query = route.QueryString,
                Route = $"/{route.ControllerName}/{route.ActionName}/{route.QueryString}",
                RouteId = route.Id,
                FunctionId = functionId,
                FunctionName = route.FunctionName
            });
        }
    }
}
