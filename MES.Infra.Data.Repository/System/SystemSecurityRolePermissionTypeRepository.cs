using MES.Application.Library.Enums;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.System
{
    public class SystemSecurityRolePermissionTypeRepository : Repository<SystemSecurityRolePermissionType>, ISystemSecurityRolePermissionTypeRepository
    {
        public SystemSecurityRolePermissionTypeRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, SystemSecurityRolePermissionType systemSecurityRolePermissionType)
        {
           return true;
        }
    }
}
