using MES.Application.Library.Enums;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.System
{
    public class SystemCompanyMailSettingRepository : Repository<SystemCompanyMailSetting>, ISystemCompanyMailSettingRepository
    {
        public SystemCompanyMailSettingRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, SystemCompanyMailSetting systemCompanyMailSetting)
        {
            return true;
        }
    }
}
