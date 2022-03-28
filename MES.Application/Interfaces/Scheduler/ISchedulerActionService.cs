using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Scheduler;
using MES.Domain.Commands.Scheduler.SchedulerAction;
using MES.Domain.Models.Scheduler;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.Scheduler
{
    public interface ISchedulerActionService : IService<SchedulerAction, SchedulerActionViewModel, CreateSchedulerActionCommand, EditSchedulerActionCommand, DeleteSchedulerActionCommand>
    {
        public Task<bool> Any();
        public Task<List<RelatedActionViewModel>> GetRelatedActionByPlanRowId(string rowId);
        public Task<List<PresentationNotifierModel>> CreateScheduler(CreateSchedulerActionViewModel input, string userId);
        public Task<EditSchedulerActionViewModel> GetEditSchedulerData(string rowId);
        public Task<List<PresentationNotifierModel>> EditScheduler(EditSchedulerActionViewModel input);
        public Task<List<SchedulerActionFilterViewModel>> GetFilterData(string keyword, string selected);
        public Task<IPagedList<SchedulerActionViewModel>> GetAll(int pageNumber, int pageSize);
        public Task<IPagedList<SchedulerActionViewModel>> GetAll(PagedListRequestModel requestModel, string query);
    }
}
