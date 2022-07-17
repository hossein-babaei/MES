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
using System;
using MES.Application.Library.Helpers;

namespace MES.Application.Services.System
{
    public class SystemReportConnectionService : Service<SystemReportConnection, SystemReportConnectionViewModel, CreateSystemReportConnectionCommand, EditSystemReportConnectionCommand, DeleteSystemReportConnectionCommand>, ISystemReportConnectionService
    {
        private readonly IMapper _autoMapper;
        private readonly IMediatorHandler _bus;
        private readonly ISystemReportConnectionRepository _repository;
        private readonly IGlobalSearchService _globalSearchService;
        private readonly ISystemReportQueryDataRepository _queryDataRepository;

        public SystemReportConnectionService(ISystemReportConnectionRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService, ISystemReportQueryDataRepository queryDataRepository) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemReportConnectionCommand(), new EditSystemReportConnectionCommand(), new DeleteSystemReportConnectionCommand())
        {
            _autoMapper = autoMapper;
            _bus = bus;
            _repository = repository;
            _globalSearchService = globalSearchService;
            _queryDataRepository = queryDataRepository;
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

        public async Task<List<(string ColumnName, string ColumnType)>> GetQueryProperties(long reportQueryDataId, long reportConnectionId)
        {
            string connectionString = await _repository.Get().Where(a => a.Id.Equals(reportConnectionId)).Select(a => a.ConnectionString).FirstOrDefaultAsync();
            string queryString = await _queryDataRepository.Get().Where(a => a.Id.Equals(reportQueryDataId)).Select(a => a.QueryString).FirstOrDefaultAsync();
            SqlDataAccess sqlDataAccess = new(connectionString);
            var columns = sqlDataAccess.GetTableColumns(queryString);

            List<(string ColumnName, string ColumnType)> result = new();

            foreach (var col in columns)
            {
                if (!col.ColumnName.Equals("RowId") && !col.ColumnName.Equals("RowVersion"))
                    result.Add((col.ColumnName, col.ColumnType.Name));
            }

            return result;
        }

        public async Task<SystemReportConnectionViewModel> GetReportWizardSingleConnection()
        {
            var connections = await _repository.Get().AsNoTracking().ProjectTo<SystemReportConnectionViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();

            if (connections.Count == 1)
                return connections.First();
            else
                return new SystemReportConnectionViewModel();
        }
    }
}
