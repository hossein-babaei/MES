using MES.Application.ViewModels.Scheduler;
using MES.Domain.Commands.Scheduler.SchedulerAction;
using MES.Domain.Models.Scheduler;

namespace MES.Application.Interfaces.Scheduler
{
    public interface ISchedulerActionService : IService<SchedulerAction, SchedulerActionViewModel, CreateSchedulerActionCommand, EditSchedulerActionCommand, DeleteSchedulerActionCommand>
    {
    }
}
