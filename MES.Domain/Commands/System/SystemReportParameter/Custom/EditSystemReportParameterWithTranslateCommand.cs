using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemReportParameter.Custom
{
    public class EditSystemReportParameterWithTranslateCommand : Command
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public SystemReportParameterType ParameterType { get; set; }
        public long? SystemReportListParameterId { get; set; }
    }
}
