using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.System
{
    public class SystemNavigationMapTypeRepository : Repository<SystemNavigationMapType>, ISystemNavigationMapTypeRepository
    {
        public SystemNavigationMapTypeRepository(DbFactory dbFactory) : base(dbFactory, Validation) { }

        private static bool Validation()
        {
            return 1 == 1;
        }
    }
}
