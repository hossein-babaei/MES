using MES.Application.Library.Enums;
using System.Collections.Generic;

namespace MES.Domain.Commands.System.SystemReport.Custom
{
    public class CreateSystemReportCustomCommand : SystemReportCommand
    {
        public List<SystemReportParameterDetailViewModel> Parameters { get; set; }
    }

    public class SystemReportParameterDetailViewModel
    {
        public long SystemReportParameterId { get; set; }
        public int Sequence { get; set; }
        public string FilterColumn { get; set; }
        public string DefaultValue { get; set; }
        public long? SystemicValueId { get; set; }
        public bool SystemicValueVisibility { get; set; }
        public ReportFilterOperator FilterOperator { get; set; }
    }
}
