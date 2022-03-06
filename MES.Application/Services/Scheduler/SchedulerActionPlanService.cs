using AutoMapper;
using MES.Application.Interfaces.Scheduler;
using MES.Application.ViewModels.Scheduler;
using MES.Domain.Commands.Scheduler.SchedulerActionPlan;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Scheduler;
using MES.Domain.Models.Scheduler;

namespace MES.Application.Services.Scheduler
{
    public class SchedulerActionPlanService : Service<SchedulerActionPlan, SchedulerActionPlanViewModel, CreateSchedulerActionPlanCommand, EditSchedulerActionPlanCommand, DeleteSchedulerActionPlanCommand>, ISchedulerActionPlanService
    {
        public SchedulerActionPlanService(ISchedulerActionPlanRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSchedulerActionPlanCommand(), new EditSchedulerActionPlanCommand(), new DeleteSchedulerActionPlanCommand())
        {
        }
    }
}
