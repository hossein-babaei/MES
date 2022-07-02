using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Extenstions;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReportListParameter;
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
    public class SystemReportListParameterService : Service<SystemReportListParameter, SystemReportListParameterViewModel, CreateSystemReportListParameterCommand, EditSystemReportListParameterCommand, DeleteSystemReportListParameterCommand>, ISystemReportListParameterService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemReportListParameterRepository _repository;
        private readonly IGlobalSearchService _globalSearchService;

        public SystemReportListParameterService(ISystemReportListParameterRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(modelValidator, repository, bus, autoMapper, new CreateSystemReportListParameterCommand(), new EditSystemReportListParameterCommand(), new DeleteSystemReportListParameterCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
            _globalSearchService = globalSearchService;
        }

        public async Task<IPagedList<SystemReportListParameterViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemReportListParameterViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.ListKey).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemReportListParameterViewModel>> GetAll(PagedListRequestModel requestModel)
        {
            return await _repository.Get(_globalSearchService.MakeExpression<SystemReportListParameter>(requestModel, nameof(SystemReportListParameter.Id), "desc")).AsNoTracking()
                .ProjectTo<SystemReportListParameterViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }
    }
}
