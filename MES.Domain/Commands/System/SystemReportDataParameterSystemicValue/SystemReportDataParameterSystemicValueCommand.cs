using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemReportDataParameterSystemicValue
{
    public class SystemReportDataParameterSystemicValueCommand : Command
    {
        public long Id { get; set; }
        public string ValueTitle { get; set; }
        public SystemReportParameterType ValueType { get; set; }
    }
}
