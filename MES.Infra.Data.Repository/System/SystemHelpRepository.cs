using MES.Domain.Base.Interfaces;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;
using System;

namespace MES.Infra.Data.Repository.System
{
    public class SystemHelpRepository : Repository<SystemHelp>, ISystemHelpRepository
    {

        public SystemHelpRepository(DbFactory dbFactory) : base(dbFactory, Validation) { }

        private static bool Validation()
        {
            return 1 == 1;
        }
    }
}
