using MES.Application.Library.Enums;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.System
{
    public class SystemSecurityUserPermissionRepository : Repository<SystemSecurityUserPermission>, ISystemSecurityUserPermissionRepository
    {
        public SystemSecurityUserPermissionRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, SystemSecurityUserPermission systemSecurityUserPermission)
        {
           return true;
        }
    }
}
