using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReportDataParameterSystemicValue
{
    public class CreateSystemReportDataParameterSystemicValueCommand : SystemReportDataParameterSystemicValueCommand
    {
        public CreateSystemReportDataParameterSystemicValueCommand()
        {

        }

        public CreateSystemReportDataParameterSystemicValueCommand(string valueTitle, SystemReportParameterType valueType)
        {
            ValueTitle = valueTitle;
            ValueType = valueType;
        }
    }
}
