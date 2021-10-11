using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.System
{
    public class SystemSecurityUserPermissionTypeRepository : Repository<SystemSecurityUserPermissionType>, ISystemSecurityUserPermissionTypeRepository
    {
        public SystemSecurityUserPermissionTypeRepository(DbFactory dbFactory) : base(dbFactory, Validation) { }

        private static bool Validation()
        {
            return 1 == 1;
        }
    }
}
