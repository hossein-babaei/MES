using AutoMapper;
using MES.Application.Interfaces.Scheduler;
using MES.Application.Library.Extenstions;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Scheduler;
using MES.Domain.Commands.Scheduler.SchedulerPlan;
using MES.Domain.Commands.Scheduler.SchedulerPlan.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Scheduler;
using MES.Domain.Models.Scheduler;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using AutoMapper.QueryableExtensions;
using X.PagedList;
using MES.Application.Library.ModelValidator;
using MES.Domain.Interfaces.Helpers;
using MES.Application.Library.GlobalSearch;

namespace MES.Application.Services.Scheduler
{
    public class SchedulerPlanService : Service<SchedulerPlan, SchedulerPlanViewModel, CreateSchedulerPlanCommand, EditSchedulerPlanCommand, DeleteSchedulerPlanCommand>, ISchedulerPlanService
    {
        private readonly IMapper _autoMapper;
        private readonly IMediatorHandler _bus;
        private readonly ISchedulerPlanRepository _repository;
        private readonly ISchedulerActionRepository _schedulerActionRepository;
        private readonly ISchedulerActionPlanRepository _schedulerActionPlanRepository;
        private readonly IGlobalSearchService _globalSearchService;

        public SchedulerPlanService(ISchedulerPlanRepository repository, IMediatorHandler bus, IMapper autoMapper, ISchedulerActionRepository schedulerActionRepository, ISchedulerActionPlanRepository schedulerActionPlanRepository, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSchedulerPlanCommand(), new EditSchedulerPlanCommand(), new DeleteSchedulerPlanCommand())
        {
            _autoMapper = autoMapper;
            _bus = bus;
            _repository = repository;
            _schedulerActionRepository = schedulerActionRepository;
            _schedulerActionPlanRepository = schedulerActionPlanRepository;
            _globalSearchService = globalSearchService;
        }

        public async Task<List<PresentationNotifierModel>> CreatePlan(CreateSchedulerPlanViewModel input)
        {
            return await _bus.SendCommand(new CreateSchedulerPlanCustomCommand
            {
                DailyEveryEndingAtTime = input.DailyEveryEndingAtTime,
                DailyEveryStartingAtTime = input.DailyEveryStartingAtTime,
                DailyEveryTime = input.DailyEveryTime,
                DailyEveryType = input.DailyEveryType,
                DailyFrequenceType = input.DailyFrequenceType,
                DailyOnceTime = input.DailyOnceTime,
                DayOfMonth = input.DayOfMonth,
                EndDate = input.EndDate,
                Frequency = input.Frequency,
                IsActive = input.IsActive,
                OneTimeOccurrenceDate = input.OneTimeOccurrenceDate,
                OneTimeOccurrenceTime = input.OneTimeOccurrenceTime,
                RecursEvery = input.RecursEvery,
                StartDate = input.StartDate,
                Title = input.Title,
                Type = input.Type,
                Weekdays = input.Weekdays
            });
        }

        public async Task<List<PresentationNotifierModel>> EditPlan(EditSchedulerPlanViewModel input)
        {
            var cmd = new EditSchedulerPlanCustomCommand
            {
                DailyEveryEndingAtTime = input.DailyEveryEndingAtTime,
                DailyEveryStartingAtTime = input.DailyEveryStartingAtTime,
                DailyEveryTime = input.DailyEveryTime,
                DailyEveryType = input.DailyEveryType,
                DailyFrequenceType = input.DailyFrequenceType,
                DailyOnceTime = input.DailyOnceTime,
                DayOfMonth = input.DayOfMonth,
                EndDate = input.EndDate,
                Frequency = input.Frequency,
                IsActive = input.IsActive,
                OneTimeOccurrenceDate = input.OneTimeOccurrenceDate,
                OneTimeOccurrenceTime = input.OneTimeOccurrenceTime,
                RecursEvery = input.RecursEvery,
                StartDate = input.StartDate,
                Title = input.Title,
                Type = input.Type,
                Weekdays = input.Weekdays,
                SelectedActionIds = input.SelectedActionIds,
                RowId = input.RowId,
                SchedulerActions = new List<SchedulerActions>()
            };
            foreach (var item in input.SchedulerActions)
            {
                cmd.SchedulerActions.Add(new SchedulerActions
                {
                    ActionName = item.ActionName,
                    ActionType = item.ActionType,
                    BaseUrl = item.BaseUrl,
                    Id = item.Id,
                    IsActive = item.IsActive,
                    IsSystemic = item.IsSystemic,
                    QueryString = item.QueryString,
                    RowId = item.RowId,
                    UserId = item.UserId
                });
            }
            return await _bus.SendCommand(cmd);
        }

        public async Task<IPagedList<SchedulerPlanManagementViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SchedulerPlanManagementViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.Id).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SchedulerPlanManagementViewModel>> GetAll(PagedListRequestModel requestModel)
        {
            return await _repository.Get(_globalSearchService.MakeExpression<SchedulerPlan>(requestModel, nameof(SchedulerPlan.Id), "desc")).AsNoTracking().ProjectTo<SchedulerPlanManagementViewModel>(_autoMapper.ConfigurationProvider)
                .OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<EditSchedulerPlanViewModel> GetEditData(string id)
        {
            var item = await _repository.Get().FirstOrDefaultAsync(a => a.RowId.Equals(id));

            var model = new EditSchedulerPlanViewModel
            {
                IsActive = item.IsActive,
                DailyEveryTime = item.DailyEveryTime,
                DailyEveryType = item.DailyEveryType,
                DailyFrequenceType = item.DailyFrequenceType,
                DayOfMonth = item.DayOfMonth,
                Frequency = item.Frequency,
                Weekdays = item.Weekdays,
                RecursEvery = item.RecursEvery,
                RowId = item.RowId,
                Title = item.Title,
                Type = item.Type,
                StartDate = item.StartDate.ToString("yyyy/MM/dd"),
                EndDate = item.EndDate.HasValue ? item.EndDate.Value.ToString("yyyy/MM/dd", CultureInfo.GetCultureInfo("en-US")) : "",
                OneTimeOccurrenceDate = item.OneTimeOccurrenceTime.HasValue ? item.OneTimeOccurrenceTime.Value.ToString("yyyy/MM/dd") : "",
                OneTimeOccurrenceTime = item.OneTimeOccurrenceTime.HasValue ? item.OneTimeOccurrenceTime.Value.ToString("HH:mm:ss") : "",
                SchedulerActions = await _schedulerActionRepository.Get().AsNoTracking()
                .Where(a => _schedulerActionPlanRepository.Get().Where(x => x.SchedulerPlanId.Equals(item.Id)).Select(x => x.SchedulerActionId).ToList().Contains(a.Id))
                .ProjectTo<SchedulerActionViewModel>(_autoMapper.ConfigurationProvider).ToListAsync()
            };

            foreach (var action in model.SchedulerActions)
            {
                if (action.Equals(model.SchedulerActions.Last()))
                    model.SelectedActionIds += action.RowId;
                else
                    model.SelectedActionIds += $"{action.RowId},";
            }

            if (item.DailyEveryEndingAtTime != 0)
            {
                int hour = item.DailyEveryEndingAtTime / 60;
                int minutes = item.DailyEveryEndingAtTime % 60;

                model.DailyEveryEndingAtTime = hour < 10 ? $"0{hour}" : hour.ToString();
                model.DailyEveryEndingAtTime += ":";
                model.DailyEveryEndingAtTime += minutes < 10 ? $"0{minutes}" : minutes.ToString();
            }

            if (item.DailyEveryStartingAtTime != 0)
            {
                int hour = item.DailyEveryStartingAtTime / 60;
                int minutes = item.DailyEveryStartingAtTime % 60;

                model.DailyEveryStartingAtTime = hour < 10 ? $"0{hour}" : hour.ToString();
                model.DailyEveryStartingAtTime += ":";
                model.DailyEveryStartingAtTime += minutes < 10 ? $"0{minutes}" : minutes.ToString();
            }

            if (item.DailyOnceTime != 0)
            {
                int hour = item.DailyOnceTime / 60;
                int minutes = item.DailyOnceTime % 60;

                model.DailyOnceTime = hour < 10 ? $"0{hour}" : hour.ToString();
                model.DailyOnceTime += ":";
                model.DailyOnceTime += minutes < 10 ? $"0{minutes}" : minutes.ToString();
            }

            return model;
        }

        public async Task<List<SchedulerPlanFilterViewModel>> GetFilterData(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return new List<SchedulerPlanFilterViewModel>();
            else
                return await _repository.Get().AsNoTracking().Where(a => a.Title.Contains(key))
                    .ProjectTo<SchedulerPlanFilterViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
