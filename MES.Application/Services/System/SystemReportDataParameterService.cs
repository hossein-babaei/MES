using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Extenstions;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReportDataParameter;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using X.PagedList;
using MES.Application.Library.GlobalSearch;
using System.Collections.Generic;

namespace MES.Application.Services.System
{
    public class SystemReportDataParameterService : Service<SystemReportDataParameter, SystemReportDataParameterViewModel, CreateSystemReportDataParameterCommand, EditSystemReportDataParameterCommand, DeleteSystemReportDataParameterCommand>, ISystemReportDataParameterService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemReportDataParameterRepository _repository;

        public SystemReportDataParameterService(ISystemReportDataParameterRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemReportDataParameterCommand(), new EditSystemReportDataParameterCommand(), new DeleteSystemReportDataParameterCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<IPagedList<SystemReportDataParameterViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemReportDataParameterViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.Id).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemReportDataParameterViewModel>> GetAll(PagedListRequestModel requestModel, string query)
        {
            return await _repository.RawSql(query).AsNoTracking()
                .ProjectTo<SystemReportDataParameterViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<List<SystemReportDataParameterDetailViewModel>> GetReportDataParamterList(long reportId)
        {
            return await _repository.Get().Include(a => a.SystemReportParameter).Where(a => a.SystemReportId.Equals(reportId))
                .ProjectTo<SystemReportDataParameterDetailViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Sequence).ToListAsync();
        }
    }
}
