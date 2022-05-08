using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.Scheduler;
using MES.Application.Library.Extenstions;
using MES.Application.ViewModels.Scheduler;
using MES.Domain.Commands.Scheduler.SchedulerActionPlan;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces;
using MES.Domain.Interfaces.Scheduler;
using MES.Domain.Models.Scheduler;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Services.Scheduler
{
    public class SchedulerActionPlanService : Service<SchedulerActionPlan, SchedulerActionPlanViewModel, CreateSchedulerActionPlanCommand, EditSchedulerActionPlanCommand, DeleteSchedulerActionPlanCommand>, ISchedulerActionPlanService
    {
        private readonly IMapper _autoMapper;
        private readonly IDatabaseViewsRepository _viewsRepository;

        public SchedulerActionPlanService(IHttpContextAccessor httpContextAccessor, ISchedulerActionPlanRepository repository, IMediatorHandler bus, IMapper autoMapper, IDatabaseViewsRepository viewsRepository, IMemoryCache memoryCache) : base(memoryCache, httpContextAccessor, repository, bus, autoMapper, new CreateSchedulerActionPlanCommand(), new EditSchedulerActionPlanCommand(), new DeleteSchedulerActionPlanCommand())
        {
            _autoMapper = autoMapper;
            _viewsRepository = viewsRepository;
        }

        public async Task<IPagedList<SchedulerActionPlanManagementViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _viewsRepository.SchedulerActionPlanView().AsNoTracking()
                .ProjectTo<SchedulerActionPlanManagementViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.Id).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SchedulerActionPlanManagementViewModel>> GetAll(PagedListRequestModel requestModel, string query)
        {
            return await _viewsRepository.SchedulerActionPlanView(query).AsNoTracking()
                .ProjectTo<SchedulerActionPlanManagementViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }
    }
}
