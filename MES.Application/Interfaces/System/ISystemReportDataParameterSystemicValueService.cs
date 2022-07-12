using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReportDataParameterSystemicValue;
using MES.Domain.Models.System;

namespace MES.Application.Interfaces.System
{
    public interface ISystemReportDataParameterSystemicValueService : IService<SystemReportDataParameterSystemicValue, SystemReportDataParameterSystemicValueViewModel, CreateSystemReportDataParameterSystemicValueCommand, EditSystemReportDataParameterSystemicValueCommand, DeleteSystemReportDataParameterSystemicValueCommand>
    {
    }
}
