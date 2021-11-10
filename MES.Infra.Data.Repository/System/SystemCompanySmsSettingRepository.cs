using MES.Application.Library.Enums;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.System
{
    public class SystemCompanySmsSettingRepository : Repository<SystemCompanySmsSetting>, ISystemCompanySmsSettingRepository
    {
        public SystemCompanySmsSettingRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, SystemCompanySmsSetting systemCompanySmsSetting)
        {
            return true;
        }
    }
}
