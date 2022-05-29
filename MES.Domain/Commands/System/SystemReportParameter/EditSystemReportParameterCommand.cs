using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReportParameter
{
    public class EditSystemReportParameterCommand : SystemReportParameterCommand
    {
        public EditSystemReportParameterCommand()
        {

        }

        public EditSystemReportParameterCommand(long id, string title, SystemReportParameterType parameterType, long? systemReportListParameterId)
        {
            Id = id;
            Title = title;
            ParameterType = parameterType;
            SystemReportListParameterId = systemReportListParameterId;
        }
    }
}
