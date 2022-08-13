using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Extenstions;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReportParameter;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using X.PagedList;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.Enums;
using System.Collections.Generic;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportParameter.Custom;

namespace MES.Application.Services.System
{
    public class SystemReportParameterService : Service<SystemReportParameter, SystemReportParameterViewModel, CreateSystemReportParameterCommand, EditSystemReportParameterCommand, DeleteSystemReportParameterCommand>, ISystemReportParameterService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemReportParameterRepository _repository;
        private readonly IGlobalSearchService _globalSearchService;
        private readonly IMediatorHandler _bus;

        public SystemReportParameterService(ISystemReportParameterRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemReportParameterCommand(), new EditSystemReportParameterCommand(), new DeleteSystemReportParameterCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
            _globalSearchService = globalSearchService;
            _bus = bus;
        }

        public async Task<List<PresentationNotifierModel>> CreateWithTranslate(SystemReportParameterViewModel input)
        {
            return await _bus.SendCommand(new CreateSystemReportParameterWithTranslateCommand 
            {
                Title = input.Title,
                SystemReportListParameterId = input.SystemReportListParameterId,
                ParameterType = input.ParameterType
            });
        }

        public async Task<List<PresentationNotifierModel>> EditWithTranslate(SystemReportParameterViewModel input)
        {
            return await _bus.SendCommand(new EditSystemReportParameterWithTranslateCommand
            {
                Id = input.Id,
                Title = input.Title,
                SystemReportListParameterId = input.SystemReportListParameterId,
                ParameterType = input.ParameterType
            });
        }

        public async Task<IPagedList<SystemReportParameterViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemReportParameterViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Title).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemReportParameterViewModel>> GetAll(PagedListRequestModel requestModel)
        {
            return await _repository.Get(_globalSearchService.MakeExpression<SystemReportParameter>(requestModel, nameof(SystemReportParameter.Id), "desc")).AsNoTracking()
                .ProjectTo<SystemReportParameterViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<SystemReportParameterType> GetParameterTypeById(long reportParameterId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.Id.Equals(reportParameterId)).Select(a => a.ParameterType).FirstOrDefaultAsync();
        }
    }
}
