using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.Helpers
{
    public interface ISecurityPermissionFunctionService
    {
        public Task CreateDefaultSecurityRolePermission(string roleId);
        public Task CreateDefaultSecurityUserPermission(string userId);
        public Task UpdateRolePermissionTypeOnRoleChanged(string userId);
        public Task UpdateRolePermissionTypeForUserPermission(string roleId, List<SystemSecurityRolePermission> changedFunctions);
    }
}
