using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemRoute;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemRouteService : Service<SystemRoute, SystemRouteViewModel, CreateSystemRouteCommand, EditSystemRouteCommand, DeleteSystemRouteCommand>, ISystemRouteService
    {
        private readonly ISystemRouteRepository _repository;

        public SystemRouteService(ISystemRouteRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemRouteCommand(), new EditSystemRouteCommand(), new DeleteSystemRouteCommand())
        {
            _repository = repository;
        }

        public async Task<SystemRouteFunctionRoutePairViewModel> FindFunctionIdAndRouteIdByRouteName(string displayName)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.DisplayName.Equals(displayName)).Select(a => new SystemRouteFunctionRoutePairViewModel
            {
                FunctionId = a.FunctionId,
                RouteId = a.Id
            }).FirstOrDefaultAsync();
        }
    }
}
