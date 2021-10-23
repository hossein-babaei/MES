using MES.Application.Library.Enums;
using MES.Domain.Base.Interfaces;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;
using System;

namespace MES.Infra.Data.Repository.System
{
    public class SystemHelpRepository : Repository<SystemHelp>, ISystemHelpRepository
    {

        public SystemHelpRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, SystemHelp systemHelp)
        {
           return true;
        }
    }
}
