using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemModel;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemModelService : Service<SystemModel, SystemModelViewModel, CreateSystemModelCommand, EditSystemModelCommand, DeleteSystemModelCommand>, ISystemModelService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemModelRepository _repository;
        public SystemModelService(ISystemModelRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemModelCommand(), new EditSystemModelCommand(), new DeleteSystemModelCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<List<SystemModelWithPropetiesForCacheViewModel>> GetModelWithPropertiesForCache()
        {
            return await _repository.Get().Include(a => a.Properties_SystemModelId.Where(a => a.SearchVisibility)).AsNoTracking()
                .ProjectTo<SystemModelWithPropetiesForCacheViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
