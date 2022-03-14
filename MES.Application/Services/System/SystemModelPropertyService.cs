using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemModelProperty;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemModelPropertyService : Service<SystemModelProperty, SystemModelPropertyViewModel, CreateSystemModelPropertyCommand, EditSystemModelPropertyCommand, DeleteSystemModelPropertyCommand>, ISystemModelPropertyService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemModelPropertyRepository _repository;
        public SystemModelPropertyService(ISystemModelPropertyRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemModelPropertyCommand(), new EditSystemModelPropertyCommand(), new DeleteSystemModelPropertyCommand())
        {
            _repository = repository;
        }

        public async Task<List<SystemModelPropertyViewModel>> GetModelProperties(long modelId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.SystemModelId.Equals(modelId)).ProjectTo<SystemModelPropertyViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
