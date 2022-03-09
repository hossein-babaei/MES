using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemNavigationMap;
using MES.Domain.Commands.System.SystemNavigationMap.Custom;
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
        private readonly IMediatorHandler _bus;
        private readonly IMapper _autoMapper;
        private readonly ISystemNavigationMapRepository _repository;

        public SystemNavigationMapService(ISystemNavigationMapRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemNavigationMapCommand(), new EditSystemNavigationMapCommand(), new DeleteSystemNavigationMapCommand())
        {
            _bus = bus;
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<bool> AnyChildren(long parentId)
        {
            return await _repository.Get().AsNoTracking().AnyAsync(a => a.ParentId.Equals(parentId));
        }

        public async Task<List<PresentationNotifierModel>> CreateNavigationMap(CreateNavigationMapViewModel input, string culture, bool isChild)
        {
            return await _bus.SendCommand(new CreateSystemNavigationMapCustomCommand
            {
                Culture = culture,
                FunctionId = input.FunctionId,
                FunctionRouteQueryString = input.FunctionRouteQueryString,
                FunctionRouteRowId = input.FunctionRouteRowId,
                FunctionRouteType = input.FunctionRouteType,
                Icon = input.Icon,
                IsChild = isChild,
                ParentId = input.ParentId,
                Sequence = input.Sequence,
                Title = input.Title,
                TranslatedTitle = input.TranslatedTitle,
                Type = input.Type,
                TypeId = input.TypeId,
                Url = input.Url
            });
        }

        public async Task<List<SystemNavigationMapViewModel>> GetListByTypeId(long typeId, int nodeLevelLimit)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.TypeId.Equals(typeId) && a.TreeId.GetLevel() <= nodeLevelLimit)
                .ProjectTo<SystemNavigationMapViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<int> MaxChildSequence(long parentId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.ParentId.Equals(parentId)).MaxAsync(a => a.Sequence);
        }
    }
}
