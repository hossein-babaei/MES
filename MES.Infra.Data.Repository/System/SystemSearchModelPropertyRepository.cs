using MES.Application.Library.Enums;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.System
{
    public class SystemSearchModelPropertyRepository : Repository<SystemSearchModelProperty>, ISystemSearchModelPropertyRepository
    {
        public SystemSearchModelPropertyRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, SystemSearchModelProperty systemSearchModelProperty)
        {
           return true;
        }
    }
}
