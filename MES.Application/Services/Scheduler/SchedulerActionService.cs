using AutoMapper;
using MES.Application.Interfaces.Scheduler;
using MES.Application.Library.Extenstions;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Scheduler;
using MES.Domain.Commands.Scheduler.SchedulerAction;
using MES.Domain.Commands.Scheduler.SchedulerAction.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Scheduler;
using MES.Domain.Models.Scheduler;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using AutoMapper.QueryableExtensions;
using X.PagedList;
using MES.Application.Library.ModelValidator;
using MES.Domain.Interfaces.Helpers;
using MES.Application.Library.GlobalSearch;

namespace MES.Application.Services.Scheduler
{
    public class SchedulerActionService : Service<SchedulerAction, SchedulerActionViewModel, CreateSchedulerActionCommand, EditSchedulerActionCommand, DeleteSchedulerActionCommand>, ISchedulerActionService
    {
        private readonly IMapper _autoMapper;
        private readonly IMediatorHandler _bus;
        private readonly ISchedulerActionRepository _repository;
        private readonly ISchedulerActionPlanRepository _schedulerActionPlanRepository;
        private readonly ISchedulerPlanRepository _schedulerPlanRepository;
        private readonly IGlobalSearchService _globalSearchService;

        public SchedulerActionService(ISchedulerActionRepository repository, IMediatorHandler bus, IMapper autoMapper, ISchedulerActionPlanRepository schedulerActionPlanRepository, ISchedulerPlanRepository schedulerPlanRepository, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSchedulerActionCommand(), new EditSchedulerActionCommand(), new DeleteSchedulerActionCommand())
        {
            _autoMapper = autoMapper;
            _bus = bus;
            _repository = repository;
            _schedulerActionPlanRepository = schedulerActionPlanRepository;
            _schedulerPlanRepository = schedulerPlanRepository;
            _globalSearchService = globalSearchService;
        }

        public async Task<bool> Any()
        {
            return await _repository.Get().AnyAsync();
        }

        public async Task<List<PresentationNotifierModel>> CreateScheduler(CreateSchedulerActionViewModel input, string userId)
        {
            return await _bus.SendCommand(new CreateSchedulerCustomCommand
            {
                ActionName = input.ActionName,
                ActionType = input.ActionType,
                BaseUrl = input.BaseUrl,
                IsActive = input.IsActive,
                IsSystemic = input.IsSystemic,
                QueryString = input.QueryString,
                SelectedPlansId = input.SelectedPlansId,
                UserId = userId
            });
        }

        public async Task<List<PresentationNotifierModel>> EditScheduler(EditSchedulerActionViewModel input)
        {
            return await _bus.SendCommand(new EditSchedulerCustomCommand
            {
                ActionName = input.ActionName,
                ActionType = input.ActionType,
                BaseUrl = input.BaseUrl,
                IsSystemic = input.IsSystemic,
                IsActive = input.IsActive,
                QueryString = input.QueryString,
                RowId = input.RowId,
                SelectedPlansId = input.SelectedPlansId
            });
        }

        public async Task<IPagedList<SchedulerActionViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SchedulerActionViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.Id).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SchedulerActionViewModel>> GetAll(PagedListRequestModel requestModel)
        {
            return await _repository.Get(_globalSearchService.MakeExpression<SchedulerAction>(requestModel, nameof(SchedulerAction.Id), "desc")).AsNoTracking().ProjectTo<SchedulerActionViewModel>(_autoMapper.ConfigurationProvider)
                .OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<EditSchedulerActionViewModel> GetEditSchedulerData(string rowId)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.RowId.Equals(rowId));

            if (item == null)
                return new EditSchedulerActionViewModel();

            var vm = new EditSchedulerActionViewModel
            {
                ActionName = item.ActionName,
                RowId = item.RowId,
                ActionType = item.ActionType,
                BaseUrl = item.BaseUrl,
                IsActive = item.IsActive,
                IsSystemic = item.IsSystemic,
                QueryString = item.QueryString,
                SchedulerPlans = await _schedulerPlanRepository.Get().AsNoTracking()
                .Where(a => _schedulerActionPlanRepository.Get().Where(b => b.SchedulerActionId.Equals(item.Id)).Select(b => b.SchedulerPlanId).ToList().Contains(a.Id))
                .ProjectTo<SchedulerPlanViewModel>(_autoMapper.ConfigurationProvider)
                .ToListAsync()
            };

            foreach (var plan in vm.SchedulerPlans)
            {
                if (plan.Equals(vm.SchedulerPlans.Last()))
                    vm.SelectedPlansId += plan.RowId;
                else
                    vm.SelectedPlansId += $"{plan.RowId},";
            }

            return vm;
        }

        public async Task<List<SchedulerActionFilterViewModel>> GetFilterData(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return new List<SchedulerActionFilterViewModel>();
            else
                return await _repository.Get().AsNoTracking().Where(a => a.ActionName.Contains(keyword))
                    .ProjectTo<SchedulerActionFilterViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<RelatedActionViewModel>> GetRelatedActionByPlanRowId(string rowId)
        {
            return await _schedulerActionPlanRepository.Get().Include(a => a.SchedulerAction).Include(a => a.SchedulerPlan).AsNoTracking()
                .Where(a => a.SchedulerPlan.RowId.Equals(rowId)).ProjectTo<RelatedActionViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Name).ToListAsync();
        }
    }
}
