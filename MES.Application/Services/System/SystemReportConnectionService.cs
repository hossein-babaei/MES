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

namespace MES.Application.Services.System
{
    public class SystemReportConnectionService : Service<SystemReportConnection, SystemReportConnectionViewModel, CreateSystemReportConnectionCommand, EditSystemReportConnectionCommand, DeleteSystemReportConnectionCommand>, ISystemReportConnectionService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemReportConnectionRepository _repository;

        public SystemReportConnectionService(ISystemReportConnectionRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator) : base(modelValidator, repository, bus, autoMapper, new CreateSystemReportConnectionCommand(), new EditSystemReportConnectionCommand(), new DeleteSystemReportConnectionCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<IPagedList<SystemReportConnectionViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemReportConnectionViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Title).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemReportConnectionViewModel>> GetAll(PagedListRequestModel requestModel, string query)
        {
            return await _repository.RawSql(query).AsNoTracking()
                .ProjectTo<SystemReportConnectionViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }
    }
}
