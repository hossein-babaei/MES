using AutoMapper;
using MES.Application.Interfaces.Scheduler;
using MES.Application.ViewModels.Scheduler;
using MES.Domain.Commands.Scheduler.SchedulerAction;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Scheduler;
using MES.Domain.Models.Scheduler;

namespace MES.Application.Services.Scheduler
{
    public class SchedulerActionService : Service<SchedulerAction, SchedulerActionViewModel, CreateSchedulerActionCommand, EditSchedulerActionCommand, DeleteSchedulerActionCommand>, ISchedulerActionService
    {
        public SchedulerActionService(ISchedulerActionRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSchedulerActionCommand(), new EditSchedulerActionCommand(), new DeleteSchedulerActionCommand())
        {
        }
    }
}
