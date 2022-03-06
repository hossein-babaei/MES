using AutoMapper;
using MES.Application.Interfaces.Scheduler;
using MES.Application.ViewModels.Scheduler;
using MES.Domain.Commands.Scheduler.SchedulerPlan;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Scheduler;
using MES.Domain.Models.Scheduler;

namespace MES.Application.Services.Scheduler
{
    public class SchedulerPlanService : Service<SchedulerPlan, SchedulerPlanViewModel, CreateSchedulerPlanCommand, EditSchedulerPlanCommand, DeleteSchedulerPlanCommand>, ISchedulerPlanService
    {
        public SchedulerPlanService(ISchedulerPlanRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSchedulerPlanCommand(), new EditSchedulerPlanCommand(), new DeleteSchedulerPlanCommand())
        {
        }
    }
}
