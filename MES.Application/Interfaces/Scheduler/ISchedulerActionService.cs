using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Scheduler;
using MES.Domain.Commands.Scheduler.SchedulerAction;
using MES.Domain.Models.Scheduler;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.Scheduler
{
    public interface ISchedulerActionService : IService<SchedulerAction, SchedulerActionViewModel, CreateSchedulerActionCommand, EditSchedulerActionCommand, DeleteSchedulerActionCommand>
    {
        public Task<bool> Any();
        public Task<List<PresentationNotifierModel>> CreateScheduler(CreateSchedulerActionViewModel input, string userId);
        public Task<EditSchedulerActionViewModel> GetEditSchedulerData(string rowId);
    }
}
