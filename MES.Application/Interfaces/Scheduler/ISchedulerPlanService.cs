using MES.Application.ViewModels.Scheduler;
using MES.Domain.Commands.Scheduler.SchedulerPlan;
using MES.Domain.Models.Scheduler;

namespace MES.Application.Interfaces.Scheduler
{
    public interface ISchedulerPlanService : IService<SchedulerPlan, SchedulerPlanViewModel, CreateSchedulerPlanCommand, EditSchedulerPlanCommand, DeleteSchedulerPlanCommand>
    {
    }
}
