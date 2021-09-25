using MES.Domain.Models;
using MES.Infra.Data.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SecurityTreeUpdateController : ControllerBase
    {
        private readonly ApplicationDbContext db;
        public SecurityTreeUpdateController(ApplicationDbContext context)
        {
            db = context;
        }

        private enum SystemPermissionTypes
        {
            Read,
            Delete,
            Create,
            GetUpdate,
            PostUpdate,
            Print,
            Export,
            Email,
            Execute,
            Other,
            Full,
            Deny,
            NotSet // used only in user permission
        }


        [HttpPut]
        public async Task<StatusCodeResult> ResolveChanges()
        {
            var modules = await db.SystemModule.AsNoTracking().ToListAsync();
            var subModules = await db.SystemSubModule.AsNoTracking().ToListAsync();
            var functions = await db.SystemFunction.AsNoTracking().ToListAsync();

            var userPermissions = await db.SystemSecurityUserPermissions.Include(a => a.Parent).Include(a => a.Types_UserPermissionId).ToListAsync();
            var users = await db.Users.AsNoTracking().ToListAsync();
            bool isSave = false;

            var userPermissionsToAdd = new List<SystemSecurityUserPermission>();
            var userPermissionsToUpdate = new List<SystemSecurityUserPermission>();
            var userPermissionsToRemove = new List<SystemSecurityUserPermission>();

            foreach (var user in users)
            {
                var thisUserPermissions = userPermissions.Where(a => a.UserId.Equals(user.Id)).ToList();
                //handling changes
                foreach (var userPermission in thisUserPermissions)
                {
                    if (userPermission.SubModuleId.HasValue)
                    {
                        var sub = subModules.SingleOrDefault(a => a.Id.Equals(userPermission.SubModuleId.Value) && !a.ModuleId.Equals(userPermission.Parent.ModuleId.Value));
                        if (sub != null)
                        {
                            var up = thisUserPermissions.SingleOrDefault(a => a.ModuleId.HasValue && a.ModuleId.Value.Equals(sub.ModuleId));
                            if (up != null)
                            {
                                userPermission.ParentId = up.Id;
                                userPermissionsToUpdate.Add(userPermission);
                            }
                        }
                    }
                    else if (userPermission.FunctionId.HasValue)
                    {
                        var func = functions.SingleOrDefault(a => a.Id.Equals(userPermission.FunctionId.Value) && !a.SubModuleId.Equals(userPermission.Parent.SubModuleId.Value));
                        if (func != null)
                        {
                            var up = thisUserPermissions.SingleOrDefault(a => a.SubModuleId.HasValue && a.SubModuleId.Value.Equals(func.SubModuleId));
                            if (up != null)
                            {
                                userPermission.ParentId = up.Id;
                                userPermissionsToUpdate.Add(userPermission);
                            }
                        }
                    }
                }

                //handling remove
                var deprecedPermissionsWithModule = thisUserPermissions.Where(a => a.ModuleId.HasValue && !modules.Select(a => a.Id).Contains(a.ModuleId.Value));
                if (deprecedPermissionsWithModule.Any())
                    userPermissionsToRemove.AddRange(deprecedPermissionsWithModule);

                var deprecedPermissionsWithSub = thisUserPermissions.Where(a => a.SubModuleId.HasValue && !subModules.Select(a => a.Id).Contains(a.SubModuleId.Value));
                if (deprecedPermissionsWithSub.Any())
                    userPermissionsToRemove.AddRange(deprecedPermissionsWithSub);

                var deprecedPermissionsWithFunc = thisUserPermissions.Where(a => a.FunctionId.HasValue && !functions.Select(a => a.Id).Contains(a.FunctionId.Value));
                if (deprecedPermissionsWithFunc.Any())
                    userPermissionsToRemove.AddRange(deprecedPermissionsWithFunc);


                //handling create
                var newModules = modules.Where(a => !thisUserPermissions.Where(a => a.ModuleId.HasValue).Select(a => a.ModuleId.Value).Contains(a.Id)).Select(a => a.Id);
                
                if (newModules.Any())
                {
                    foreach (var nm in newModules)
                    {
                        var newItem = new SystemSecurityUserPermission
                        {
                            ModuleId = nm,
                            UserId = user.Id,
                            RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString()
                        };
                        newItem.Types_UserPermissionId = new List<SystemSecurityUserPermissionType>
                        {
                            new SystemSecurityUserPermissionType
                            {
                                SystemSecurityUserPermission = newItem,
                                Type = (Application.Library.Enums.SystemPermissionTypes)SystemPermissionTypes.NotSet
                            }
                        };
                        userPermissionsToAdd.Add(newItem);
                    }
                }

                var newSubs = subModules.Where(a => !thisUserPermissions.Where(a => a.SubModuleId.HasValue).Select(a => a.SubModuleId.Value).Contains(a.Id)).Select(a => new { a.Id, a.ModuleId });
                if (newSubs.Any())
                {
                    foreach (var ns in newSubs)
                    {
                        var newItem = new SystemSecurityUserPermission
                        {
                            Parent = userPermissionsToAdd.Any(a => a.ModuleId.Equals(ns.ModuleId) && a.UserId.Equals(user.Id)) ?
                            userPermissionsToAdd.Single(a => a.ModuleId.Equals(ns.ModuleId) && a.UserId.Equals(user.Id)) : thisUserPermissions.Single(a => a.ModuleId.Equals(ns.ModuleId)),
                            SubModuleId = ns.Id,
                            UserId = user.Id,
                            RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString()
                        };
                        newItem.Types_UserPermissionId = new List<SystemSecurityUserPermissionType>
                        {
                            new SystemSecurityUserPermissionType
                            {
                                SystemSecurityUserPermission = newItem,
                                Type = (Application.Library.Enums.SystemPermissionTypes)SystemPermissionTypes.NotSet
                            }
                        };
                        userPermissionsToAdd.Add(newItem);
                    }
                }

                var newFunctions = functions.Where(a => !thisUserPermissions.Where(a => a.FunctionId.HasValue).Select(a => a.FunctionId.Value).Contains(a.Id)).Select(a => new { a.Id, a.SubModuleId });
                if (newFunctions.Any())
                {
                    foreach (var nf in newFunctions)
                    {
                        var newItem = new SystemSecurityUserPermission
                        {
                            Parent = userPermissionsToAdd.Any(a => a.SubModuleId.Equals(nf.SubModuleId) && a.UserId.Equals(user.Id)) ?
                            userPermissionsToAdd.Single(a => a.SubModuleId.Equals(nf.SubModuleId) && a.UserId.Equals(user.Id)) : thisUserPermissions.Single(a => a.SubModuleId.Equals(nf.SubModuleId)),
                            FunctionId = nf.Id,
                            UserId = user.Id,
                            RolePermissionType = ((Application.Library.Enums.SystemPermissionTypes)SystemPermissionTypes.Deny).ToString()
                        };
                        newItem.Types_UserPermissionId = new List<SystemSecurityUserPermissionType>
                        {
                            new SystemSecurityUserPermissionType
                            {
                                SystemSecurityUserPermission = newItem,
                                Type = (Application.Library.Enums.SystemPermissionTypes)SystemPermissionTypes.NotSet
                            }
                        };
                        userPermissionsToAdd.Add(newItem);
                    }
                }
            }

            if (userPermissionsToAdd.Any())
            {
                isSave = true;
                db.AddRange(userPermissionsToAdd.AsEnumerable());
            }

            if (userPermissionsToRemove.Any())
            {
                isSave = true;
                foreach (var item in userPermissionsToRemove)
                    db.RemoveRange(item.Types_UserPermissionId.AsEnumerable());

                db.RemoveRange(userPermissionsToRemove.AsEnumerable());
            }

            if (userPermissionsToUpdate.Any())
            {
                isSave = true;
                db.UpdateRange(userPermissionsToUpdate.AsEnumerable());
            }


            var rolePermissions = await db.SystemSecurityRolePermissions.Include(a => a.Parent).Include(a => a.Types_RolePermissionId).ToListAsync();
            var roles = await db.Roles.AsNoTracking().ToListAsync();

            var rolePermissionsToAdd = new List<SystemSecurityRolePermission>();
            var rolePermissionsToRemove = new List<SystemSecurityRolePermission>();
            var rolePermissionsToUpdate = new List<SystemSecurityRolePermission>();

            foreach (var role in roles)
            {
                var thisRolePermissions = rolePermissions.Where(a => a.RoleId.Equals(role.Id)).ToList();

                //handling changes
                foreach (var rolePermission in thisRolePermissions)
                {
                    if (rolePermission.SubModuleId.HasValue)
                    {
                        var sub = subModules.SingleOrDefault(a => a.Id.Equals(rolePermission.SubModuleId.Value) && !a.ModuleId.Equals(rolePermission.Parent.ModuleId.Value));
                        if (sub != null)
                        {
                            var up = thisRolePermissions.SingleOrDefault(a => a.ModuleId.HasValue && a.ModuleId.Value.Equals(sub.ModuleId));
                            if (up != null)
                            {
                                rolePermission.ParentId = up.Id;
                                rolePermissionsToUpdate.Add(rolePermission);
                            }
                        }
                    }
                    else if (rolePermission.FunctionId.HasValue)
                    {
                        var func = functions.SingleOrDefault(a => a.Id.Equals(rolePermission.FunctionId.Value) && !a.SubModuleId.Equals(rolePermission.Parent.SubModuleId.Value));
                        if (func != null)
                        {
                            var up = thisRolePermissions.SingleOrDefault(a => a.SubModuleId.HasValue && a.SubModuleId.Value.Equals(func.SubModuleId));
                            if (up != null)
                            {
                                rolePermission.ParentId = up.Id;
                                rolePermissionsToUpdate.Add(rolePermission);
                            }
                        }
                    }
                }

                //handling remove
                var deprecedPermissionsWithModule = thisRolePermissions.Where(a => a.ModuleId.HasValue && !modules.Select(a => a.Id).Contains(a.ModuleId.Value));
                if (deprecedPermissionsWithModule.Any())
                    rolePermissionsToRemove.AddRange(deprecedPermissionsWithModule);

                var deprecedPermissionsWithSub = thisRolePermissions.Where(a => a.SubModuleId.HasValue && !subModules.Select(a => a.Id).Contains(a.SubModuleId.Value));
                if (deprecedPermissionsWithSub.Any())
                    rolePermissionsToRemove.AddRange(deprecedPermissionsWithSub);

                var deprecedPermissionsWithFunc = thisRolePermissions.Where(a => a.FunctionId.HasValue && !functions.Select(a => a.Id).Contains(a.FunctionId.Value));
                if (deprecedPermissionsWithFunc.Any())
                    rolePermissionsToRemove.AddRange(deprecedPermissionsWithFunc);

                //handling create
                var newModules = modules.Where(a => !thisRolePermissions.Where(a => a.ModuleId.HasValue).Select(a => a.ModuleId.Value).Contains(a.Id)).Select(a => a.Id);
                if (newModules.Any())
                {
                    foreach (var nm in newModules)
                    {
                        var newItem = new SystemSecurityRolePermission
                        {
                            ModuleId = nm,
                            RoleId = role.Id,
                        };
                        newItem.Types_RolePermissionId = new List<SystemSecurityRolePermissionType>
                        {
                            new SystemSecurityRolePermissionType
                            {
                                SystemSecurityRolePermission = newItem,
                                Type = (Application.Library.Enums.SystemPermissionTypes)SystemPermissionTypes.Deny
                            }
                        };
                        rolePermissionsToAdd.Add(newItem);
                    }
                }

                var newSubs = subModules.Where(a => !thisRolePermissions.Where(a => a.SubModuleId.HasValue).Select(a => a.SubModuleId.Value).Contains(a.Id)).Select(a => new { a.Id, a.ModuleId });
                if (newSubs.Any())
                {
                    foreach (var ns in newSubs)
                    {
                        var newItem = new SystemSecurityRolePermission
                        {
                            Parent = rolePermissionsToAdd.Any(a => a.ModuleId.Equals(ns.ModuleId) && a.RoleId.Equals(role.Id)) ?
                            rolePermissionsToAdd.Single(a => a.ModuleId.Equals(ns.ModuleId) && a.RoleId.Equals(role.Id)) : thisRolePermissions.Single(a => a.ModuleId.Equals(ns.ModuleId)),
                            SubModuleId = ns.Id,
                            RoleId = role.Id,
                        };
                        newItem.Types_RolePermissionId = new List<SystemSecurityRolePermissionType>
                        {
                            new SystemSecurityRolePermissionType
                            {
                                SystemSecurityRolePermission = newItem,
                                Type = (Application.Library.Enums.SystemPermissionTypes)SystemPermissionTypes.Deny
                            }
                        };
                        rolePermissionsToAdd.Add(newItem);
                    }
                }

                var newFunctions = functions.Where(a => !thisRolePermissions.Where(a => a.FunctionId.HasValue).Select(a => a.FunctionId.Value).Contains(a.Id)).Select(a => new { a.Id, a.SubModuleId });
                if (newFunctions.Any())
                {
                    foreach (var nf in newFunctions)
                    {
                        var newItem = new SystemSecurityRolePermission
                        {
                            Parent = rolePermissionsToAdd.Any(a => a.SubModuleId.Equals(nf.SubModuleId) && a.RoleId.Equals(role.Id)) ?
                            rolePermissionsToAdd.Single(a => a.SubModuleId.Equals(nf.SubModuleId) && a.RoleId.Equals(role.Id)) : thisRolePermissions.Single(a => a.SubModuleId.Equals(nf.SubModuleId)),
                            FunctionId = nf.Id,
                            RoleId = role.Id,
                        };
                        newItem.Types_RolePermissionId = new List<SystemSecurityRolePermissionType>
                        {
                            new SystemSecurityRolePermissionType
                            {
                                SystemSecurityRolePermission = newItem,
                                Type = (Application.Library.Enums.SystemPermissionTypes)SystemPermissionTypes.Deny
                            }
                        };
                        rolePermissionsToAdd.Add(newItem);
                    }
                }
            }

            if (rolePermissionsToAdd.Any())
            {
                isSave = true;
                db.AddRange(rolePermissionsToAdd.AsEnumerable());
            }

            if (rolePermissionsToRemove.Any())
            {
                isSave = true;
                foreach (var item in rolePermissionsToRemove)
                    db.RemoveRange(item.Types_RolePermissionId.AsEnumerable());

                db.RemoveRange(rolePermissionsToRemove.AsEnumerable());
            }

            if (rolePermissionsToUpdate.Any())
            {
                isSave = true;
                db.UpdateRange(rolePermissionsToUpdate.AsEnumerable());
            }

            if (isSave)
            {
                try
                {
                    await db.SaveChangesAsync();
                }
                catch (Exception)
                {
                    return StatusCode(502);
                }
            }

            return Ok();
        }
    }
}
