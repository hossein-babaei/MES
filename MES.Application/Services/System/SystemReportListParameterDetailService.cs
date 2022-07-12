using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Extenstions;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using X.PagedList;
using MES.Application.Library.GlobalSearch;
using MES.Domain.Commands.System.SystemReportListParameterDetail;

namespace MES.Application.Services.System
{
    public class SystemReportListParameterDetailService : Service<SystemReportListParameterDetail, SystemReportListParameterDetailViewModel, CreateSystemReportListParameterDetailCommand, EditSystemReportListParameterDetailCommand, DeleteSystemReportListParameterDetailCommand>, ISystemReportListParameterDetailService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemReportListParameterDetailRepository _repository;
        private readonly ISystemReportListParameterRepository _listParameterRepository;
        private readonly IGlobalSearchService _globalSearchService;

        public SystemReportListParameterDetailService(ISystemReportListParameterDetailRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService, ISystemReportListParameterRepository listParameterRepository) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemReportListParameterDetailCommand(), new EditSystemReportListParameterDetailCommand(), new DeleteSystemReportListParameterDetailCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
            _globalSearchService = globalSearchService;
            _listParameterRepository = listParameterRepository;
        }

        public async Task<IPagedList<SystemReportListParameterDetailViewModel>> GetAll(string id, int pageNumber, int pageSize)
        {
            var listParamId = await _listParameterRepository.Get().Where(a => a.RowId.Equals(id)).Select(a => a.Id).SingleAsync();
            return await _repository.Get().AsNoTracking().Where(a => a.ReportListParameterId.Equals(listParamId)).ProjectTo<SystemReportListParameterDetailViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.ListKey).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemReportListParameterDetailViewModel>> GetAll(PagedListRequestModel requestModel)
        {
            return await _repository.Get(_globalSearchService.MakeExpression<SystemReportListParameterDetail>(requestModel, nameof(SystemReportListParameterDetail.Id), "desc")).AsNoTracking()
                .ProjectTo<SystemReportListParameterDetailViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }
    }
}
