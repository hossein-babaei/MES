using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemRoute;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemRouteService : Service<SystemRoute, SystemRouteViewModel, CreateSystemRouteCommand, EditSystemRouteCommand, DeleteSystemRouteCommand>, ISystemRouteService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemRouteRepository _repository;

        public SystemRouteService(ISystemRouteRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemRouteCommand(), new EditSystemRouteCommand(), new DeleteSystemRouteCommand())
        {
            _repository = repository;
            _autoMapper = autoMapper;
        }

        public async Task<SystemRouteFunctionRoutePairViewModel> FindFunctionIdAndRouteIdByRouteName(string displayName)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.DisplayName.Equals(displayName)).Select(a => new SystemRouteFunctionRoutePairViewModel
            {
                FunctionId = a.FunctionId,
                RouteId = a.Id
            }).FirstOrDefaultAsync();
        }

        public async Task<List<SystemRouteWithFunctionViewModel>> SystemRouteWithFunction(long languageId)
        {
            return await _repository.RouteWithFunction().AsNoTracking().Where(a => a.LanguageId.Equals(languageId)).ProjectTo<SystemRouteWithFunctionViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
