using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemFunctionModel;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemFunctionModelService : Service<SystemFunctionModel, SystemFunctionModelViewModel, CreateSystemFunctionModelCommand, EditSystemFunctionModelCommand, DeleteSystemFunctionModelCommand>, ISystemFunctionModelService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemFunctionModelRepository _repository;

        public SystemFunctionModelService(ISystemFunctionModelRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemFunctionModelCommand(), new EditSystemFunctionModelCommand(), new DeleteSystemFunctionModelCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<List<SystemFunctionModelWithModelViewModel>> SystemFunctionModelWithModelViews()
        {
            return await _repository.Get().AsNoTracking().Include(a => a.SystemModel).ThenInclude(a => a.Properties_SystemModelId)
                .ProjectTo<SystemFunctionModelWithModelViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
