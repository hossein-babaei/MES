//using MES.Application.Library.Enums;
//using MES.Domain.Models;
//using MES.Infra.Data.Context;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace Helpers.Controller
//{
//    public static class Functions
//    {
//        private enum ItemType
//        {
//            Module,
//            SubModule,
//            Function
//        }

//        public static async Task UpdateRolePermissionTypeOnRoleChanged(string userId, ApplicationDbContext db)
//        {
//            var userRoles = await db.UserRoles.AsNoTracking().Where(a => a.UserId.Equals(userId)).Select(a => a.RoleId).ToListAsync();
//            var userPermissions = await db.SystemSecurityUserPermissions.Where(a => a.UserId.Equals(userId)).ToListAsync();

//            if (userRoles.Any())
//            {
//                var rolePermissions = await db.SystemSecurityRolePermissions.Include(a => a.Types_RolePermissionId).AsNoTracking().Where(a => userRoles.Contains(a.RoleId)).ToListAsync();

//                List<long> functionIds = new();
//                functionIds = rolePermissions.Where(a => a.ModuleId.HasValue).Select(a => a.ModuleId.Value).Distinct().ToList();
//                foreach (var id in functionIds)
//                    userPermissions = EvaluateRolePermissions(id, ItemType.Module, rolePermissions.Where(a => a.ModuleId.Equals(id)).Select(a => a.Types_RolePermissionId.Select(a => a.Type)), userPermissions);

//                functionIds = rolePermissions.Where(a => a.SubModuleId.HasValue).Select(a => a.SubModuleId.Value).Distinct().ToList();
//                foreach (var id in functionIds)
//                    userPermissions = EvaluateRolePermissions(id, ItemType.SubModule, rolePermissions.Where(a => a.SubModuleId.Equals(id)).Select(a => a.Types_RolePermissionId.Select(a => a.Type)), userPermissions);

//                functionIds = rolePermissions.Where(a => a.FunctionId.HasValue).Select(a => a.FunctionId.Value).Distinct().ToList();
//                foreach (var id in functionIds)
//                    userPermissions = EvaluateRolePermissions(id, ItemType.Function, rolePermissions.Where(a => a.FunctionId.Equals(id)).Select(a => a.Types_RolePermissionId.Select(a => a.Type)), userPermissions);

//                db.Update(userPermissions);
//            }
//            else
//            {
//                foreach (var userPermission in userPermissions)
//                    userPermission.RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString();
//            }

//            try
//            {
//                await db.SaveChangesAsync();
//            }
//            catch (Exception)
//            {
//                throw;
//            }
//        }

//        public static async Task UpdateRolePermissionTypeForUserPermission(string roleId, List<SystemSecurityRolePermission> changedFunctions, ApplicationDbContext db)
//        {
//            var usersInRole = await db.UserRoles.AsNoTracking().Where(a => a.RoleId.Equals(roleId)).Select(a => a.UserId).ToListAsync();

//            var changedModuleIdList = changedFunctions.Where(a => a.ModuleId.HasValue).Select(a => a.ModuleId).ToList();
//            var changedFunctionIdList = changedFunctions.Where(a => a.FunctionId.HasValue).Select(a => a.FunctionId).ToList();
//            var changedSubModuleIdList = changedFunctions.Where(a => a.SubModuleId.HasValue).Select(a => a.SubModuleId).ToList();

//            var usersPermissions = await db.SystemSecurityUserPermissions.AsNoTracking().Where(a => usersInRole.Contains(a.UserId) &&
//            ((a.FunctionId.HasValue && changedFunctionIdList.Contains(a.FunctionId)) ||
//            (a.ModuleId.HasValue && changedModuleIdList.Contains(a.ModuleId)) ||
//            (a.SubModuleId.HasValue && changedSubModuleIdList.Contains(a.SubModuleId)))).ToListAsync();

//            foreach (var user in usersInRole)
//            {
//                var userPermissions = usersPermissions.Where(a => a.UserId.Equals(user)).ToList();

//                var rolePermissions = await db.SystemSecurityRolePermissions.Include(a => a.Types_RolePermissionId).AsNoTracking().Where(
//                    a => db.UserRoles.Select(a => a.RoleId).ToList().Contains(a.RoleId) &&
//                    ((a.FunctionId.HasValue && changedFunctionIdList.Contains(a.FunctionId)) ||
//                    (a.ModuleId.HasValue && changedModuleIdList.Contains(a.ModuleId)) ||
//                    (a.SubModuleId.HasValue && changedSubModuleIdList.Contains(a.SubModuleId)))).ToListAsync();

//                List<long> functionIds = new();
//                functionIds = rolePermissions.Where(a => a.ModuleId.HasValue).Select(a => a.ModuleId.Value).Distinct().ToList();
//                foreach (var id in functionIds)
//                    userPermissions = EvaluateRolePermissions(id, ItemType.Module, rolePermissions.Where(a => a.ModuleId.Equals(id)).Select(a => a.Types_RolePermissionId.Select(a => a.Type)), userPermissions);

//                functionIds = rolePermissions.Where(a => a.SubModuleId.HasValue).Select(a => a.SubModuleId.Value).Distinct().ToList();
//                foreach (var id in functionIds)
//                    userPermissions = EvaluateRolePermissions(id, ItemType.SubModule, rolePermissions.Where(a => a.SubModuleId.Equals(id)).Select(a => a.Types_RolePermissionId.Select(a => a.Type)), userPermissions);

//                functionIds = rolePermissions.Where(a => a.FunctionId.HasValue).Select(a => a.FunctionId.Value).Distinct().ToList();
//                foreach (var id in functionIds)
//                    userPermissions = EvaluateRolePermissions(id, ItemType.Function, rolePermissions.Where(a => a.FunctionId.Equals(id)).Select(a => a.Types_RolePermissionId.Select(a => a.Type)), userPermissions);

//                db.UpdateRange(userPermissions);
//            }

//            try
//            {
//                await db.SaveChangesAsync();
//            }
//            catch (Exception)
//            {
//                throw;
//            }


//        }

//        private static List<SystemSecurityUserPermission> EvaluateRolePermissions(long itemId, ItemType itemType, IEnumerable<IEnumerable<SystemPermissionTypes>> permissionTypes, List<SystemSecurityUserPermission> userPermissions)
//        {
//            List<SystemPermissionTypes> types = new();
//            foreach (var pt in permissionTypes)
//            {
//                types.AddRange(pt);
//            }

//            types = types.Distinct().ToList();

//            if (types.Contains(SystemPermissionTypes.Full))
//                types = new List<SystemPermissionTypes> { SystemPermissionTypes.Full };

//            if (types.Contains(SystemPermissionTypes.Deny))
//                types.Remove(SystemPermissionTypes.Deny);

//            if (itemType.Equals(ItemType.Function))
//                foreach (var permission in userPermissions.Where(a => a.FunctionId.HasValue && a.FunctionId.Value.Equals(itemId)))
//                    permission.RolePermissionType = string.Join(",", types);
//            else if (itemType.Equals(ItemType.Module))
//                foreach (var permission in userPermissions.Where(a => a.ModuleId.HasValue && a.ModuleId.Value.Equals(itemId)))
//                    permission.RolePermissionType = string.Join(",", types);
//            else
//                foreach (var permission in userPermissions.Where(a => a.SubModuleId.HasValue && a.SubModuleId.Value.Equals(itemId)))
//                    permission.RolePermissionType = string.Join(",", types);

//            return userPermissions;
//        }

//        public static async Task CreateDefaultSecurityUserPermission(string userId, ApplicationDbContext db)
//        {
//            var data = await (from a in db.SystemModule
//                              join b in db.SystemSubModule on a.Id equals b.ModuleId
//                              join c in db.SystemFunction on b.Id equals c.SubModuleId
//                              select new { a, b, c }).ToListAsync();

//            var modules = data.Select(a => a.a).Distinct().ToList();
//            var subs = data.Select(a => a.b).Distinct().ToList();
//            var funcs = data.Select(a => a.c).Distinct().ToList();

//            List<SystemSecurityUserPermission> moduleList = new();
//            foreach (var module in modules)
//            {
//                var userPermission = new SystemSecurityUserPermission
//                {
//                    ModuleId = module.Id,
//                    UserId = userId,
//                    RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString()
//                };

//                userPermission.Types_UserPermissionId = new List<SystemSecurityUserPermissionType>
//                {
//                    new SystemSecurityUserPermissionType
//                    {
//                        SystemSecurityUserPermission = userPermission,
//                        Type = SystemPermissionTypes.NotSet
//                    }
//                };
//                moduleList.Add(userPermission);
//            }

//            foreach (var sub in subs)
//            {
//                var module = moduleList.Single(a => a.ModuleId.HasValue && a.ModuleId.Equals(sub.ModuleId));

//                var userPermission = new SystemSecurityUserPermission
//                {
//                    Parent = module,
//                    SubModuleId = sub.Id,
//                    UserId = userId,
//                    RolePermissionType = (SystemPermissionTypes.Deny).ToString()
//                };

//                userPermission.Types_UserPermissionId = new List<SystemSecurityUserPermissionType>
//                {
//                    new SystemSecurityUserPermissionType
//                    {
//                        SystemSecurityUserPermission = userPermission,
//                        Type = SystemPermissionTypes.NotSet
//                    }
//                };
//                moduleList.Add(userPermission);
//            }

//            foreach (var func in funcs)
//            {
//                var subModule = moduleList.Single(a => a.SubModuleId.HasValue && a.SubModuleId.Equals(func.SubModuleId));

//                var userPermission = new SystemSecurityUserPermission
//                {
//                    Parent = subModule,
//                    FunctionId = func.Id,
//                    UserId = userId,
//                    RolePermissionType = (SystemPermissionTypes.Deny).ToString()
//                };

//                userPermission.Types_UserPermissionId = new List<SystemSecurityUserPermissionType>
//                {
//                    new SystemSecurityUserPermissionType
//                    {
//                        SystemSecurityUserPermission = userPermission,
//                        Type = SystemPermissionTypes.NotSet
//                    }
//                };
//                moduleList.Add(userPermission);
//            }

//            db.AddRange(moduleList.AsEnumerable());
//            try
//            {
//                await db.SaveChangesAsync();
//            }
//            catch (Exception)
//            {
//                throw;
//            }
//        }

//        public static async Task CreateDefaultSecurityRolePermission(string roleId, ApplicationDbContext db)
//        {
//            var data = await (from a in db.SystemModule
//                              join b in db.SystemSubModule on a.Id equals b.ModuleId
//                              join c in db.SystemFunction on b.Id equals c.SubModuleId
//                              select new { a, b, c }).ToListAsync();

//            var modules = data.Select(a => a.a).Distinct().ToList();
//            var subs = data.Select(a => a.b).Distinct().ToList();
//            var funcs = data.Select(a => a.c).Distinct().ToList();

//            List<SystemSecurityRolePermission> rolePermissionsToBeAdd = new();
//            foreach (var module in modules)
//            {
//                var rolePermission = new SystemSecurityRolePermission
//                {
//                    ModuleId = module.Id,
//                    RoleId = roleId
//                };

//                rolePermission.Types_RolePermissionId = new List<SystemSecurityRolePermissionType>
//                {
//                    new SystemSecurityRolePermissionType
//                    {
//                        SystemSecurityRolePermission = rolePermission,
//                        Type = SystemPermissionTypes.Deny
//                    }
//                };
//                rolePermissionsToBeAdd.Add(rolePermission);
//            }

//            foreach (var sub in subs)
//            {
//                var module = rolePermissionsToBeAdd.Single(a => a.ModuleId.HasValue && a.ModuleId.Equals(sub.ModuleId));
//                var rolePermission = new SystemSecurityRolePermission
//                {
//                    Parent = module,
//                    SubModuleId = sub.Id,
//                    RoleId = roleId
//                };

//                rolePermission.Types_RolePermissionId = new List<SystemSecurityRolePermissionType>
//                {
//                    new SystemSecurityRolePermissionType
//                    {
//                        SystemSecurityRolePermission = rolePermission,
//                        Type = SystemPermissionTypes.Deny
//                    }
//                };
//                rolePermissionsToBeAdd.Add(rolePermission);
//            }

//            foreach (var func in funcs)
//            {
//                var subModule = rolePermissionsToBeAdd.Single(a => a.SubModuleId.HasValue && a.SubModuleId.Equals(func.SubModuleId));

//                var rolePermission = new SystemSecurityRolePermission
//                {
//                    Parent = subModule,
//                    FunctionId = func.Id,
//                    RoleId = roleId
//                };

//                rolePermission.Types_RolePermissionId = new List<SystemSecurityRolePermissionType>
//                {
//                    new SystemSecurityRolePermissionType
//                    {
//                        SystemSecurityRolePermission = rolePermission,
//                        Type = SystemPermissionTypes.Deny
//                    }
//                };
//                rolePermissionsToBeAdd.Add(rolePermission);
//            }

//            db.AddRange(rolePermissionsToBeAdd.AsEnumerable());
//            try
//            {
//                await db.SaveChangesAsync();
//            }
//            catch (Exception)
//            {
//                throw;
//            }
//        }
//    }
//}
