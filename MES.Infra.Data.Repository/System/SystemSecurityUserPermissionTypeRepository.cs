using MES.Application.Library.Enums;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.System
{
    public class SystemSecurityUserPermissionTypeRepository : Repository<SystemSecurityUserPermissionType>, ISystemSecurityUserPermissionTypeRepository
    {
        public SystemSecurityUserPermissionTypeRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, SystemSecurityUserPermissionType systemSecurityUserPermissionType)
        {
           return true;
        }
    }
}
