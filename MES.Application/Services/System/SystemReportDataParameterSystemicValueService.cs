using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReportDataParameterSystemicValue;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;

namespace MES.Application.Services.System
{
    public class SystemReportDataParameterSystemicValueService : Service<SystemReportDataParameterSystemicValue, SystemReportDataParameterSystemicValueViewModel, CreateSystemReportDataParameterSystemicValueCommand, EditSystemReportDataParameterSystemicValueCommand, DeleteSystemReportDataParameterSystemicValueCommand>, ISystemReportDataParameterSystemicValueService
    {
        public SystemReportDataParameterSystemicValueService(ISystemReportDataParameterSystemicValueRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemReportDataParameterSystemicValueCommand(), new EditSystemReportDataParameterSystemicValueCommand(), new DeleteSystemReportDataParameterSystemicValueCommand())
        {
        }
    }
}
