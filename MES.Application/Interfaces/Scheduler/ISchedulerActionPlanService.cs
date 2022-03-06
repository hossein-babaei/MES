using MES.Application.ViewModels.Scheduler;
using MES.Domain.Commands.Scheduler.SchedulerActionPlan;
using MES.Domain.Models.Scheduler;

namespace MES.Application.Interfaces.Scheduler
{
    public interface ISchedulerActionPlanService : IService<SchedulerActionPlan, SchedulerActionPlanViewModel, CreateSchedulerActionPlanCommand, EditSchedulerActionPlanCommand, DeleteSchedulerActionPlanCommand>
    {
    }
}
