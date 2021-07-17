using MES.Data;
using MES.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Helpers
{
    public static class Functions
    {
        public static async Task UpdateRolePermissionTypeOnRoleChanged(string userId, ApplicationDbContext db)
        {
            var userRoles = await db.UserRoles.AsNoTracking().Where(a => a.UserId.Equals(userId)).Select(a => a.RoleId).ToListAsync();
            var userPermissions = await db.SystemSecurityUserPermissions.Where(a => a.UserId.Equals(userId)).ToListAsync();

            if (userRoles.Any())
            {
                var rolePermissions = await db.SystemSecurityRolePermissions.Include(a => a.Types).AsNoTracking().Where(a => userRoles.Contains(a.RoleId)).ToListAsync();
                //getting functions
            }
            else
            {
                foreach (var userPermission in userPermissions)
                    userPermission.RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString();
            }
        }

        public static async Task UpdateRolePermissionTypeForUserPermission(string roleId, List<SystemSecurityRolePermission> changedFunctions, ApplicationDbContext db)
        {
            var usersInRole = await db.UserRoles.AsNoTracking().Where(a => a.RoleId.Equals(roleId)).Select(a => a.UserId).ToListAsync();

            var usersPermissions = await db.SystemSecurityUserPermissions.AsNoTracking().Where(a =>
            usersInRole.Contains(a.UserId) && changedFunctions.Select(a => a.FunctionId).Contains(a.FunctionId)).ToListAsync();

            foreach (var user in usersInRole)
            {
                var userPermissions = usersPermissions.Where(a => a.UserId.Equals(user)).ToList();

                var rolePermissions = await db.SystemSecurityRolePermissions.Include(a => a.Types).AsNoTracking().Where(
                    a => db.UserRoles.Select(a => a.RoleId).ToList().Contains(a.RoleId)
                    && changedFunctions.Select(a => a.FunctionId).Contains(a.FunctionId)).ToListAsync();

                foreach (var function in changedFunctions)
                {
                    var permissionTypes = rolePermissions.Where(a => a.FunctionId.Equals(function.FunctionId)).Select(a => a.Types.Select(a => a.Type));

                    List<byte> types = new();
                    foreach (var pt in permissionTypes)
                    {
                        types.AddRange(pt);
                    }

                    types = types.Distinct().ToList();

                    if (types.Contains((byte)SystemPermissionTypes.Full))
                        types = new List<byte> { (byte)SystemPermissionTypes.Full };

                    if (types.Contains((byte)SystemPermissionTypes.Deny))
                        types.Remove((byte)SystemPermissionTypes.Deny);


                    foreach (var permission in userPermissions.Where(a => a.FunctionId.Equals(function.FunctionId)))
                        permission.RolePermissionType = string.Join(",", types);


                    db.UpdateRange(userPermissions);
                }
            }

            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }


        }

        public static async Task CreateDefaultSecurityUserPermission(string userId, ApplicationDbContext db)
        {
            var data = await (from a in db.SystemModule
                              join b in db.SystemSubModule on a.Id equals b.ModuleId
                              join c in db.SystemFunction on b.Id equals c.SubModuleId
                              select new { a, b, c }).ToListAsync();

            var modules = data.Select(a => a.a).Distinct().ToList();
            var subs = data.Select(a => a.b).Distinct().ToList();
            var funcs = data.Select(a => a.c).Distinct().ToList();

            List<SystemSecurityUserPermission> moduleList = new();
            foreach (var module in modules)
            {
                var userPermission = new SystemSecurityUserPermission
                {
                    ModuleId = module.Id,
                    UserId = userId,
                    RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString()
                };

                userPermission.Types = new List<SystemSecurityUserPermissionType>
                {
                    new SystemSecurityUserPermissionType
                    {
                        UserPermissionId = userPermission.Id,
                        Type = (byte)SystemPermissionTypes.NotSet
                    }
                };
                moduleList.Add(userPermission);
            }
            db.AddRange(moduleList.AsEnumerable());

            List<SystemSecurityUserPermission> subModuleList = new();
            foreach (var sub in subs)
            {
                var module = moduleList.Single(a => a.ModuleId.Equals(sub.ModuleId));

                var userPermission = new SystemSecurityUserPermission
                {
                    ParentId = module.Id,
                    SubModuleId = sub.Id,
                    UserId = userId,
                    RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString()
                };

                userPermission.Types = new List<SystemSecurityUserPermissionType>
                {
                    new SystemSecurityUserPermissionType
                    {
                        UserPermissionId = userPermission.Id,
                        Type = (byte)SystemPermissionTypes.NotSet
                    }
                };
                subModuleList.Add(userPermission);
            }
            db.AddRange(subModuleList.AsEnumerable());

            List<SystemSecurityUserPermission> functionList = new();
            foreach (var func in funcs)
            {
                var subModule = subModuleList.Single(a => a.SubModuleId.Equals(func.SubModuleId));

                var userPermission = new SystemSecurityUserPermission
                {
                    ParentId = subModule.Id,
                    FunctionId = func.Id,
                    UserId = userId,
                    RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString()
                };

                userPermission.Types = new List<SystemSecurityUserPermissionType>
                {
                    new SystemSecurityUserPermissionType
                    {
                        UserPermissionId = userPermission.Id,
                        Type = (byte)SystemPermissionTypes.NotSet
                    }
                };
                functionList.Add(userPermission);
            }
            db.AddRange(functionList.AsEnumerable());

            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static async Task CreateDefaultSecurityRolePermission(string roleId, ApplicationDbContext db)
        {
            var data = await (from a in db.SystemModule
                              join b in db.SystemSubModule on a.Id equals b.ModuleId
                              join c in db.SystemFunction on b.Id equals c.SubModuleId
                              select new { a, b, c }).ToListAsync();

            var modules = data.Select(a => a.a).Distinct().ToList();
            var subs = data.Select(a => a.b).Distinct().ToList();
            var funcs = data.Select(a => a.c).Distinct().ToList();

            List<SystemSecurityRolePermission> moduleList = new();
            foreach (var module in modules)
            {
                var rolePermission = new SystemSecurityRolePermission
                {
                    ModuleId = module.Id,
                    RoleId = roleId
                };

                rolePermission.Types = new List<SystemSecurityRolePermissionType>
                {
                    new SystemSecurityRolePermissionType
                    {
                        RolePermissionId = rolePermission.Id,
                        Type = (byte)SystemPermissionTypes.Deny
                    }
                };
                moduleList.Add(rolePermission);
            }
            db.AddRange(moduleList.AsEnumerable());

            List<SystemSecurityRolePermission> subModuleList = new();
            foreach (var sub in subs)
            {
                var module = moduleList.Single(a => a.ModuleId.Equals(sub.ModuleId));
                var rolePermission = new SystemSecurityRolePermission
                {
                    ParentId = module.Id,
                    SubModuleId = sub.Id,
                    RoleId = roleId
                };

                rolePermission.Types = new List<SystemSecurityRolePermissionType>
                {
                    new SystemSecurityRolePermissionType
                    {
                        RolePermissionId = rolePermission.Id,
                        Type = (byte)SystemPermissionTypes.Deny
                    }
                };
                subModuleList.Add(rolePermission);
            }
            db.AddRange(subModuleList.AsEnumerable());

            List<SystemSecurityRolePermission> functionList = new();
            foreach (var func in funcs)
            {
                var subModule = subModuleList.Single(a => a.SubModuleId.Equals(func.SubModuleId));

                var rolePermission = new SystemSecurityRolePermission
                {
                    ParentId = subModule.Id,
                    FunctionId = func.Id,
                    RoleId = roleId
                };

                rolePermission.Types = new List<SystemSecurityRolePermissionType>
                {
                    new SystemSecurityRolePermissionType
                    {
                        RolePermissionId = rolePermission.Id,
                        Type = (byte)SystemPermissionTypes.Deny
                    }
                };
                functionList.Add(rolePermission);
            }
            db.AddRange(functionList.AsEnumerable());
            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
