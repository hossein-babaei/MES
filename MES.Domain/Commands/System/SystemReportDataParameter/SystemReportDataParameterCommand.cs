using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemReportDataParameter
{
    public class SystemReportDataParameterCommand : Command
    {
        public long Id { get; set; }
        public long SystemReportId { get; set; }
        public long SystemReportParameterId { get; set; }
        public string FilterColumn { get; set; }
        public ReportFilterOperator FilterOperator { get; set; }
        public string DefaultValue { get; set; }
    }
}
