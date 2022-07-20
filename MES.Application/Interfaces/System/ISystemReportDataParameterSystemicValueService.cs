using MES.Application.Library.Enums;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReportDataParameterSystemicValue;
using MES.Domain.Models.System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemReportDataParameterSystemicValueService : IService<SystemReportDataParameterSystemicValue, SystemReportDataParameterSystemicValueViewModel, CreateSystemReportDataParameterSystemicValueCommand, EditSystemReportDataParameterSystemicValueCommand, DeleteSystemReportDataParameterSystemicValueCommand>
    {
        public Task<List<SystemReportDataParameterSystemicValueViewModel>> GetByType(SystemReportParameterType type);
    }
}
