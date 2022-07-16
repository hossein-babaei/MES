using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReportDataParameterSystemicValue;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemReportDataParameterSystemicValueService : Service<SystemReportDataParameterSystemicValue, SystemReportDataParameterSystemicValueViewModel, CreateSystemReportDataParameterSystemicValueCommand, EditSystemReportDataParameterSystemicValueCommand, DeleteSystemReportDataParameterSystemicValueCommand>, ISystemReportDataParameterSystemicValueService
    {
        private readonly ISystemReportDataParameterSystemicValueRepository _repository;
        private readonly IMapper _autoMapper;

        public SystemReportDataParameterSystemicValueService(ISystemReportDataParameterSystemicValueRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemReportDataParameterSystemicValueCommand(), new EditSystemReportDataParameterSystemicValueCommand(), new DeleteSystemReportDataParameterSystemicValueCommand())
        {
            _repository = repository;
            _autoMapper = autoMapper;
        }

        public async Task<List<SystemReportDataParameterSystemicValueViewModel>> GetByType(SystemReportParameterType type)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.ValueType.Equals(type))
                .ProjectTo<SystemReportDataParameterSystemicValueViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
