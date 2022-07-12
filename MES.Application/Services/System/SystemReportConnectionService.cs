using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Extenstions;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReportConnection;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using X.PagedList;
using System.Collections.Generic;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportConnection.Custom;
using MES.Application.Library.GlobalSearch;

namespace MES.Application.Services.System
{
    public class SystemReportConnectionService : Service<SystemReportConnection, SystemReportConnectionViewModel, CreateSystemReportConnectionCommand, EditSystemReportConnectionCommand, DeleteSystemReportConnectionCommand>, ISystemReportConnectionService
    {
        private readonly IMapper _autoMapper;
        private readonly IMediatorHandler _bus;
        private readonly ISystemReportConnectionRepository _repository;
        private readonly IGlobalSearchService _globalSearchService;

        public SystemReportConnectionService(ISystemReportConnectionRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemReportConnectionCommand(), new EditSystemReportConnectionCommand(), new DeleteSystemReportConnectionCommand())
        {
            _autoMapper = autoMapper;
            _bus = bus;
            _repository = repository;
            _globalSearchService = globalSearchService;
        }

        public async Task<List<PresentationNotifierModel>> CreateWithConnectionStringValidation(SystemReportConnectionViewModel input)
        {
            return await _bus.SendCommand(new CreateSystemReportConnectionCustomCommand(input.Title, input.ConnectionString, input.DatabaseType));
        }

        public async Task<List<PresentationNotifierModel>> EditWithConnectionStringValidation(SystemReportConnectionViewModel input)
        {
            return await _bus.SendCommand(new EditSystemReportConnectionCustomCommand(input.Id, input.Title, input.ConnectionString, input.DatabaseType));
        }

        public async Task<IPagedList<SystemReportConnectionViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemReportConnectionViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Title).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemReportConnectionViewModel>> GetAll(PagedListRequestModel requestModel)
        {
            return await _repository.Get(_globalSearchService.MakeExpression<SystemReportConnection>(requestModel, nameof(SystemReportConnection.Id), "desc")).AsNoTracking()
                .ProjectTo<SystemReportConnectionViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }
    }
}
