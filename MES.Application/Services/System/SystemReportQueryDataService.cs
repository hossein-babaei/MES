using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Extenstions;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReportQueryData;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks; 
using System.Linq;
using X.PagedList;
using MES.Application.Library.GlobalSearch;

namespace MES.Application.Services.System
{
    public class SystemReportQueryDataService : Service<SystemReportQueryData, SystemReportQueryDataViewModel, CreateSystemReportQueryDataCommand, EditSystemReportQueryDataCommand, DeleteSystemReportQueryDataCommand>, ISystemReportQueryDataService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemReportQueryDataRepository _repository;
        private readonly IGlobalSearchService _globalSearchService;

        public SystemReportQueryDataService(ISystemReportQueryDataRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemReportQueryDataCommand(), new EditSystemReportQueryDataCommand(), new DeleteSystemReportQueryDataCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
            _globalSearchService = globalSearchService;
        }

        public async Task<IPagedList<SystemReportQueryDataViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemReportQueryDataViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Title).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemReportQueryDataViewModel>> GetAll(PagedListRequestModel requestModel)
        {
            return await _repository.Get(_globalSearchService.MakeExpression<SystemReportQueryData>(requestModel, nameof(SystemReportQueryData.Id), "desc")).AsNoTracking()
                .ProjectTo<SystemReportQueryDataViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }
    }
}
