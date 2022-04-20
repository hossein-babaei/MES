using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemSecurityRolePermission;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemSecurityRolePermissionService : IService<SystemSecurityRolePermission, SystemSecurityRolePermissionViewModel, CreateSystemSecurityRolePermissionCommand, EditSystemSecurityRolePermissionCommand, DeleteSystemSecurityRolePermissionCommand>
    {
        public Task<bool> Any(string roleId);
        public Task<List<SecurityRolePermissionTreeViewModel>> GetRolePermissionsForBuildSecurityTree(string roleId);
    }
}
