using MES.Application.Interfaces.Helpers;
using MES.Domain.Interfaces;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Services.Helpers
{
    public class SecurityPermissionFunctionService : ISecurityPermissionFunctionService
    {
        private readonly ISecurityPermissionFunctions _securityPermissionFunctions;

        public SecurityPermissionFunctionService(ISecurityPermissionFunctions securityPermissionFunctions)
        {
            _securityPermissionFunctions = securityPermissionFunctions;
        }

        public async Task CreateDefaultSecurityRolePermission(string roleId)
        {
            await _securityPermissionFunctions.CreateDefaultSecurityRolePermission(roleId);
        }

        public async Task CreateDefaultSecurityUserPermission(string userId)
        {
            await _securityPermissionFunctions.CreateDefaultSecurityUserPermission(userId);
        }

        public async Task UpdateRolePermissionTypeForUserPermission(string roleId, List<SystemSecurityRolePermission> changedFunctions)
        {
            await _securityPermissionFunctions.UpdateRolePermissionTypeForUserPermission(roleId, changedFunctions);
        }

        public async Task UpdateRolePermissionTypeOnRoleChanged(string userId)
        {
            await _securityPermissionFunctions.UpdateRolePermissionTypeOnRoleChanged(userId);
        }
    }
}
