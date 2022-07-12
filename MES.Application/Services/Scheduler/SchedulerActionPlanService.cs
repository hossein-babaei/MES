using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.Scheduler;
using MES.Application.Library.Extenstions;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.Scheduler;
using MES.Domain.Commands.Scheduler.SchedulerActionPlan;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces;
using MES.Domain.Interfaces.Helpers;
using MES.Domain.Interfaces.Scheduler;
using MES.Domain.Models.Scheduler;
using MES.Domain.Views;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Services.Scheduler
{
    public class SchedulerActionPlanService : Service<SchedulerActionPlan, SchedulerActionPlanViewModel, CreateSchedulerActionPlanCommand, EditSchedulerActionPlanCommand, DeleteSchedulerActionPlanCommand>, ISchedulerActionPlanService
    {
        private readonly IMapper _autoMapper;
        private readonly IDatabaseViewsRepository _viewsRepository;
        private readonly IGlobalSearchService _globalSearchService;

        public SchedulerActionPlanService(ISchedulerActionPlanRepository repository, IMediatorHandler bus, IMapper autoMapper, IDatabaseViewsRepository viewsRepository, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSchedulerActionPlanCommand(), new EditSchedulerActionPlanCommand(), new DeleteSchedulerActionPlanCommand())
        {
            _autoMapper = autoMapper;
            _viewsRepository = viewsRepository;
            _globalSearchService = globalSearchService;
        }

        public async Task<IPagedList<SchedulerActionPlanManagementViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _viewsRepository.SchedulerActionPlanView().AsNoTracking()
                .ProjectTo<SchedulerActionPlanManagementViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.Id).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SchedulerActionPlanManagementViewModel>> GetAll(PagedListRequestModel requestModel)
        {
            return await _viewsRepository.SchedulerActionPlanView(_globalSearchService.MakeExpression<SchedulerActionPlanView>(requestModel, nameof(SchedulerActionPlanView.Id), "desc")).AsNoTracking()
                .ProjectTo<SchedulerActionPlanManagementViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }
    }
}
