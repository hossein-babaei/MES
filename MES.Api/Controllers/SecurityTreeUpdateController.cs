using MES.Application.Interfaces;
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
        private readonly IExecuteSqlRawAsyncService _executeSqlRaw;

        public SecurityTreeUpdateController(ApplicationDbContext context, IExecuteSqlRawAsyncService executeSqlRaw)
        {
            db = context;
            _executeSqlRaw = executeSqlRaw;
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
        public async Task<StatusCodeResult> ResolveChanges(Application.Library.Enums.SystemPermissionTypes permissionTypeForNewNodes)
        {
            var modules = await db.SystemModule.AsNoTracking().ToListAsync();
            var subModules = await db.SystemSubModule.AsNoTracking().ToListAsync();
            var functions = await db.SystemFunction.AsNoTracking().ToListAsync();
            var models = await db.SystemModel.Include(a => a.SystemFunctionModels_SystemModelId).AsNoTracking().ToListAsync();
            var functionModel = await db.SystemFunctionModel.AsNoTracking().ToListAsync();
            var modelProperties = await db.SystemModelProperties.AsNoTracking().ToListAsync();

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

                var deprecedPermissionsWithModel = thisUserPermissions.Where(a => a.ModelId.HasValue && !models.Select(a => a.Id).Contains(a.ModelId.Value));
                if (deprecedPermissionsWithModel.Any())
                    userPermissionsToRemove.AddRange(deprecedPermissionsWithModel);

                var deprecedPermissionsWithModelProperty = thisUserPermissions.Where(a => a.ModelPropertyId.HasValue && !modelProperties.Select(a => a.Id).Contains(a.ModelPropertyId.Value));
                if (deprecedPermissionsWithModelProperty.Any())
                    userPermissionsToRemove.AddRange(deprecedPermissionsWithModelProperty);


                //handling create
                var newModules = modules.Where(a => !thisUserPermissions.Where(a => a.ModuleId.HasValue).Select(a => a.ModuleId.Value).Contains(a.Id)).Select(a => a.Id);
                
                if (newModules.Any())
                {
                    foreach (var nm in newModules)
                    {
                        var newItem = new SystemSecurityUserPermission
                        {
                           TreeId = "/",
                            ModuleId = nm,
                            UserId = user.Id,
                            RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString()
                        };
                        newItem.Types_UserPermissionId = new List<SystemSecurityUserPermissionType>
                        {
                            new SystemSecurityUserPermissionType
                            {
                                SystemSecurityUserPermission = newItem,
                                Type = permissionTypeForNewNodes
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
                           TreeId = "/",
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
                                Type = permissionTypeForNewNodes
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
                           TreeId = "/",
                            Parent = userPermissionsToAdd.Any(a => a.SubModuleId.Equals(nf.SubModuleId) && a.UserId.Equals(user.Id)) ?
                            userPermissionsToAdd.Single(a => a.SubModuleId.Equals(nf.SubModuleId) && a.UserId.Equals(user.Id)) : thisUserPermissions.Single(a => a.SubModuleId.Equals(nf.SubModuleId)),
                            FunctionId = nf.Id,
                            UserId = user.Id,
                            RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString()
                        };
                        newItem.Types_UserPermissionId = new List<SystemSecurityUserPermissionType>
                        {
                            new SystemSecurityUserPermissionType
                            {
                                SystemSecurityUserPermission = newItem,
                                Type = permissionTypeForNewNodes
                            }
                        };
                        userPermissionsToAdd.Add(newItem);
                    }
                }

                var newModels = models.Where(a => !thisUserPermissions.Where(a => a.ModelId.HasValue).Select(a => a.ModelId.Value).Contains(a.Id)).Select(a => new { a.Id, a.SystemFunctionModels_SystemModelId });
                if (newModels.Any())
                {
                    foreach (var nm in newModels)
                    {
                        foreach (var nmFunc in nm.SystemFunctionModels_SystemModelId)
                        {
                            var newItem = new SystemSecurityUserPermission
                            {
                               TreeId = "/",
                                Parent = userPermissionsToAdd.Any(a => a.FunctionId.Equals(nmFunc.SystemFunctionId) && a.UserId.Equals(user.Id)) ?
                                userPermissionsToAdd.Single(a => a.FunctionId.Equals(nmFunc.SystemFunctionId) && a.UserId.Equals(user.Id)) : thisUserPermissions.Single(a => a.FunctionId.Equals(nmFunc.SystemFunctionId)),
                                ModelId = nm.Id,
                                UserId = user.Id,
                                RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString()
                            };
                            newItem.Types_UserPermissionId = new List<SystemSecurityUserPermissionType>
                        {
                            new SystemSecurityUserPermissionType
                            {
                                SystemSecurityUserPermission = newItem,
                                Type = permissionTypeForNewNodes
                            }
                        };
                            userPermissionsToAdd.Add(newItem);
                        }
                    }
                }

                var newModelProperties = modelProperties.Where(a => !thisUserPermissions.Where(a => a.ModelPropertyId.HasValue).Select(a => a.ModelPropertyId.Value).Contains(a.Id)).Select(a => new { a.Id, a.SystemModelId });
                if (newModelProperties.Any())
                {
                    foreach (var nmp in newModelProperties)
                    {
                        var currentUserPermissionsWithModel = thisUserPermissions.Where(a => a.ModelId.HasValue && a.ModelId.Value.Equals(nmp.SystemModelId)).ToList();

                        foreach (var item in currentUserPermissionsWithModel)
                        {
                            var newItem = new SystemSecurityUserPermission
                            {
                               TreeId = "/",
                                Parent = item,
                                ModelPropertyId = nmp.Id,
                                UserId = user.Id,
                                RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString()
                            };
                            newItem.Types_UserPermissionId = new List<SystemSecurityUserPermissionType>
                        {
                            new SystemSecurityUserPermissionType
                            {
                                SystemSecurityUserPermission = newItem,
                                Type = permissionTypeForNewNodes
                            }
                        };
                            userPermissionsToAdd.Add(newItem);
                        }

                        var toCreateUserPermissionsWithModel = userPermissionsToAdd.Where(a => a.ModelId.HasValue && a.ModelId.Value.Equals(nmp.SystemModelId) && a.UserId.Equals(user.Id)).ToList();

                        foreach (var item in toCreateUserPermissionsWithModel)
                        {
                            var newItem = new SystemSecurityUserPermission
                            {
                               TreeId = "/",
                                Parent = item,
                                ModelPropertyId = nmp.Id,
                                UserId = user.Id,
                                RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString()
                            };
                            newItem.Types_UserPermissionId = new List<SystemSecurityUserPermissionType>
                        {
                            new SystemSecurityUserPermissionType
                            {
                                SystemSecurityUserPermission = newItem,
                                Type = permissionTypeForNewNodes
                            }
                        };
                            userPermissionsToAdd.Add(newItem);
                        }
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

                var deprecedPermissionsWithModel = thisRolePermissions.Where(a => a.ModelId.HasValue && !models.Select(a => a.Id).Contains(a.ModelId.Value));
                if (deprecedPermissionsWithModel.Any())
                    rolePermissionsToRemove.AddRange(deprecedPermissionsWithModel);

                var deprecedPermissionsWithModelProperty = thisRolePermissions.Where(a => a.ModelPropertyId.HasValue && !modelProperties.Select(a => a.Id).Contains(a.ModelPropertyId.Value));
                if (deprecedPermissionsWithModelProperty.Any())
                    rolePermissionsToRemove.AddRange(deprecedPermissionsWithModelProperty);

                //handling create
                var newModules = modules.Where(a => !thisRolePermissions.Where(a => a.ModuleId.HasValue).Select(a => a.ModuleId.Value).Contains(a.Id)).Select(a => a.Id);
                if (newModules.Any())
                {
                    foreach (var nm in newModules)
                    {
                        var newItem = new SystemSecurityRolePermission
                        {
                           TreeId = "/",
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
                           TreeId = "/",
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
                           TreeId = "/",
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

                var newModels = models.Where(a => !thisRolePermissions.Where(a => a.ModelId.HasValue).Select(a => a.ModelId.Value).Contains(a.Id)).Select(a => new { a.Id, a.SystemFunctionModels_SystemModelId });
                if (newModels.Any())
                {
                    foreach (var nm in newModels)
                    {
                        foreach (var nmFunc in nm.SystemFunctionModels_SystemModelId)
                        {
                            var newItem = new SystemSecurityRolePermission
                            {
                               TreeId = "/",
                                Parent = rolePermissionsToAdd.Any(a => a.FunctionId.Equals(nmFunc.SystemFunctionId) && a.RoleId.Equals(role.Id)) ?
                                rolePermissionsToAdd.Single(a => a.FunctionId.Equals(nmFunc.SystemFunctionId) && a.RoleId.Equals(role.Id)) : thisRolePermissions.Single(a => a.FunctionId.Equals(nmFunc.SystemFunctionId)),
                                ModelId = nm.Id,
                                RoleId = role.Id
                            };
                            newItem.Types_RolePermissionId = new List<SystemSecurityRolePermissionType>
                        {
                            new SystemSecurityRolePermissionType
                            {
                                SystemSecurityRolePermission = newItem,
                                Type = (Application.Library.Enums.SystemPermissionTypes)SystemPermissionTypes.NotSet
                            }
                        };
                            rolePermissionsToAdd.Add(newItem);
                        }
                    }
                }

                var newModelProperties = modelProperties.Where(a => !thisRolePermissions.Where(a => a.ModelPropertyId.HasValue).Select(a => a.ModelPropertyId.Value).Contains(a.Id)).Select(a => new { a.Id, a.SystemModelId });
                if (newModelProperties.Any())
                {
                    foreach (var nmp in newModelProperties)
                    {
                        var currentUserPermissionsWithModel = thisRolePermissions.Where(a => a.ModelId.HasValue && a.ModelId.Value.Equals(nmp.SystemModelId)).ToList();

                        foreach (var item in currentUserPermissionsWithModel)
                        {
                            var newItem = new SystemSecurityRolePermission
                            {
                               TreeId = "/",
                                Parent = item,
                                ModelPropertyId = nmp.Id,
                                RoleId = role.Id
                            };
                            newItem.Types_RolePermissionId = new List<SystemSecurityRolePermissionType>
                        {
                            new SystemSecurityRolePermissionType
                            {
                                SystemSecurityRolePermission = newItem,
                                Type = (Application.Library.Enums.SystemPermissionTypes)SystemPermissionTypes.NotSet
                            }
                        };
                            rolePermissionsToAdd.Add(newItem);
                        }

                        var toCreateUserPermissionsWithModel = rolePermissionsToAdd.Where(a => a.ModelId.HasValue && a.ModelId.Value.Equals(nmp.SystemModelId) && a.RoleId.Equals(role.Id)).ToList();

                        foreach (var item in toCreateUserPermissionsWithModel)
                        {
                            var newItem = new SystemSecurityRolePermission
                            {
                               TreeId = "/",
                                Parent = item,
                                ModelPropertyId = nmp.Id,
                                RoleId = role.Id
                            };
                            newItem.Types_RolePermissionId = new List<SystemSecurityRolePermissionType>
                        {
                            new SystemSecurityRolePermissionType
                            {
                                SystemSecurityRolePermission = newItem,
                                Type = (Application.Library.Enums.SystemPermissionTypes)SystemPermissionTypes.NotSet
                            }
                        };
                            rolePermissionsToAdd.Add(newItem);
                        }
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
            await _executeSqlRaw.CreateSecurityUserPermissionTreeId();
            await _executeSqlRaw.CreateSecurityRolePermissionTreeId();

            return Ok();
        }
    }
}
