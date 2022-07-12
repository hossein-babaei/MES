using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.Models;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemSearchModel;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemSearchModelService : Service<SystemSearchModel, SystemSearchModelViewModel, CreateSystemSearchModelCommand, EditSystemSearchModelCommand, DeleteSystemSearchModelCommand>, ISystemSearchModelService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemSearchModelRepository _repository;
        public SystemSearchModelService(ISystemSearchModelRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemSearchModelCommand(), new EditSystemSearchModelCommand(), new DeleteSystemSearchModelCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<List<SystemSearchModelsCacheModel>> GetModelWithPropertiesForCache()
        {
            return await _repository.Get().Include(a => a.Properties_SystemSearchModelId).AsNoTracking()
                .ProjectTo<SystemSearchModelsCacheModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
