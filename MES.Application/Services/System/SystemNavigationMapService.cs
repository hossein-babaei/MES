using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemNavigationMap;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemNavigationMapService : Service<SystemNavigationMap, SystemNavigationMapViewModel, CreateSystemNavigationMapCommand, EditSystemNavigationMapCommand, DeleteSystemNavigationMapCommand>, ISystemNavigationMapService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemNavigationMapRepository _repository;

        public SystemNavigationMapService(ISystemNavigationMapRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemNavigationMapCommand(), new EditSystemNavigationMapCommand(), new DeleteSystemNavigationMapCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<List<SystemNavigationMapViewModel>> GetListByTypeId(long typeId, int nodeLevelLimit)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.TypeId.Equals(typeId) && a.TreeId.GetLevel() <= nodeLevelLimit)
                .ProjectTo<SystemNavigationMapViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
