using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.System.SystemReport.Custom;
using MES.Domain.Interfaces.Helpers;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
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
        private readonly IExecuteSqlRawAsyncRepository _executeSqlRawAsync;
        private readonly IUnitOfWork _unitOfWork;

        public CreateSystemReportNavigationMapHandler(IPresentationNotifier notifier, ISystemReportRepository repository, ISystemRouteRepository routeRepository, ISystemNavigationMapRepository navigationMapRepository, IExecuteSqlRawAsyncRepository executeSqlRawAsync, IUnitOfWork unitOfWork)
        {
            _notifier = notifier;
            _repository = repository;
            _routeRepository = routeRepository;
            _navigationMapRepository = navigationMapRepository;
            _executeSqlRawAsync = executeSqlRawAsync;
            _unitOfWork = unitOfWork;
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
                var nMap = new Models.SystemNavigationMap
                {
                    FunctionId = report.SystemFunctionId,
                    IsChild = true,
                    ParentId = item.Id,
                    RouteId = route.Id,
                    Type = Application.Library.Enums.NavigationMapTypes.Function,
                    TypeId = item.TypeId,
                    Title = report.Title,
                    Sequence = 1,
                    Url = $"/{route.ControllerName}/{route.ActionName}/{route.QueryString}"
                };

                _navigationMapRepository.Add(nMap);

                try
                {
                    await _unitOfWork.CommitAsync();

                    await _executeSqlRawAsync.CreateNavigationMapTreeId(nMap.Id);
                }
                catch (global::System.Exception ex)
                {
                    throw new global::System.Exception(ex.Message, ex.InnerException);
                }
            }

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
