using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReport.Custom;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReport.Custom
{
    public class CreateSystemReportNavigationMapHandler : IRequestHandler<CreateSystemReportNavigationMapCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportRepository _repository;
        private readonly ISystemRouteRepository _routeRepository;
        private readonly ISystemNavigationMapRepository _navigationMapRepository;

        public CreateSystemReportNavigationMapHandler(IPresentationNotifier notifier, ISystemReportRepository repository, ISystemRouteRepository routeRepository, ISystemNavigationMapRepository navigationMapRepository)
        {
            _notifier = notifier;
            _repository = repository;
            _routeRepository = routeRepository;
            _navigationMapRepository = navigationMapRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemReportNavigationMapCommand request, CancellationToken cancellationToken)
        {
            var report = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.RowId.Equals(request.ReportRowId));
            var route = await _routeRepository.Get().AsNoTracking().Where(a => a.FunctionId.HasValue && a.FunctionId.Value.Equals(report.SystemFunctionId)).FirstOrDefaultAsync();

            var currentNavigationMaps = await _navigationMapRepository.Get().Where(a => a.FunctionId.Equals(report.SystemFunctionId) && a.RouteId.Equals(route.Id)).ToListAsync();
            if (currentNavigationMaps.Any())
                _navigationMapRepository.DeleteRange(currentNavigationMaps);


            foreach (var item in request.Items)
            {
                _navigationMapRepository.Add(new Models.SystemNavigationMap
                {
                    FunctionId = report.SystemFunctionId,
                    IsChild = true,
                    ParentId = item.Id,
                    RouteId = route.Id,
                    Type = Application.Library.Enums.NavigationMapTypes.Function,
                    TypeId = item.TypeId,
                    Title = report.Title,
                    Sequence = 1
                });
            }

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
