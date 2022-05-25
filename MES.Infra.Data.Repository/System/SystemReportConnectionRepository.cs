using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using MES.Infra.Data.Base;
using System.Collections.Generic;

namespace MES.Infra.Data.Repository.System
{
    public class SystemReportConnectionRepository : Repository<SystemReportConnection>, ISystemReportConnectionRepository
    {

        public SystemReportConnectionRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private List<PresentationNotifierModel> Validation(CommandType commandType, SystemReportConnection systemReportConnection)
        {
            return new List<PresentationNotifierModel>();
        }
    }
}
