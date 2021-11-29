using MES.Application.Library.Enums;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.System
{
    public class SystemRoleRepository : Repository<ApplicationRole>, ISystemRoleRepository
    {
        public SystemRoleRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, ApplicationRole applicationRole)
        {
            return true;
        }
    }
}
