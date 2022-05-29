using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReportParameter
{
    public class CreateSystemReportParameterCommand : SystemReportParameterCommand
    {
        public CreateSystemReportParameterCommand()
        {

        }

        public CreateSystemReportParameterCommand(string title, SystemReportParameterType parameterType, long? systemReportListParameterId)
        {
            Title = title;
            ParameterType = parameterType;
            SystemReportListParameterId = systemReportListParameterId;
        }
    }
}
