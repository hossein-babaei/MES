using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using MES.Infra.Data.Base;
using System.Collections.Generic;

namespace MES.Infra.Data.Repository.System
{
    public class SystemReportListParameterRepository : Repository<SystemReportListParameter>, ISystemReportListParameterRepository
    {

        public SystemReportListParameterRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private List<PresentationNotifierModel> Validation(CommandType commandType, SystemReportListParameter systemReportListParameter)
        {
            return new List<PresentationNotifierModel>();
        }
    }
}
