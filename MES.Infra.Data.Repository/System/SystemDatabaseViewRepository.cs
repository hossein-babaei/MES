using MES.Application.Library.Enums;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.System
{
    public class SystemDatabaseViewRepository : Repository<SystemDatabaseView>, ISystemDatabaseViewRepository
    {
        public SystemDatabaseViewRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, SystemDatabaseView systemDatabaseView)
        {
            return true;
        }
    }
}
