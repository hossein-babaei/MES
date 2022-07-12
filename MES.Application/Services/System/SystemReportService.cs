using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Extenstions;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReport;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using X.PagedList;
using MES.Application.Library.GlobalSearch;
using System.Collections.Generic;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReport.Custom;

namespace MES.Application.Services.System
{
    public class SystemReportService : Service<SystemReport, SystemReportViewModel, CreateSystemReportCommand, EditSystemReportCommand, DeleteSystemReportCommand>, ISystemReportService
    {
        private readonly IMediatorHandler _bus;
        private readonly IMapper _autoMapper;
        private readonly ISystemReportRepository _repository;
        private readonly IGlobalSearchService _globalSearchService;

        public SystemReportService(ISystemReportRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemReportCommand(), new EditSystemReportCommand(), new DeleteSystemReportCommand())
        {
            _bus = bus;
            _autoMapper = autoMapper;
            _repository = repository;
            _globalSearchService = globalSearchService;
        }

        public async Task<List<PresentationNotifierModel>> CreateSystemReport(SystemReportViewModel input, string[] SystemReportParameterId)
        {
            return await _bus.SendCommand(new CreateSystemReportCustomCommand
            {
                ReportDataType = input.ReportDataType,
                ReportType = input.ReportType,
                SystemReportConnectionId = input.SystemReportConnectionId,
                SystemReportQueryDataId = input.SystemReportQueryDataId,
                SystemReportParameterId = SystemReportParameterId,
                Title = input.Title
            });
        }

        public async Task<IPagedList<SystemReportManagementViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemReportManagementViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Title).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemReportManagementViewModel>> GetAll(PagedListRequestModel requestModel)
        {
            return await _repository.Get(_globalSearchService.MakeExpression<SystemReport>(requestModel, nameof(SystemReport.Title), "asc")).AsNoTracking()
                .ProjectTo<SystemReportManagementViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }
    }
}
