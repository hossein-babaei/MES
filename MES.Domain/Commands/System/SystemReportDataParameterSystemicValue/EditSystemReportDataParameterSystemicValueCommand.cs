using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReportDataParameterSystemicValue
{
    public class EditSystemReportDataParameterSystemicValueCommand : SystemReportDataParameterSystemicValueCommand
    {
        public EditSystemReportDataParameterSystemicValueCommand()
        {

        }

        public EditSystemReportDataParameterSystemicValueCommand(long id, string valueTitle, SystemReportParameterType valueType)
        {
            Id = id;
            ValueTitle = valueTitle;
            ValueType = valueType;
        }
    }
}
