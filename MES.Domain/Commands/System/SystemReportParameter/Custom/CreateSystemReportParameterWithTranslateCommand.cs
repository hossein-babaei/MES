using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemReportParameter.Custom
{
    public class CreateSystemReportParameterWithTranslateCommand : Command
    {
        public string Title { get; set; }
        public SystemReportParameterType ParameterType { get; set; }
        public long? SystemReportListParameterId { get; set; }
    }
}
