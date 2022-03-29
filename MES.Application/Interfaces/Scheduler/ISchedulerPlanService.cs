using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Scheduler;
using MES.Domain.Commands.Scheduler.SchedulerPlan;
using MES.Domain.Models.Scheduler;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.Scheduler
{
    public interface ISchedulerPlanService : IService<SchedulerPlan, SchedulerPlanViewModel, CreateSchedulerPlanCommand, EditSchedulerPlanCommand, DeleteSchedulerPlanCommand>
    {
        public Task<List<PresentationNotifierModel>> CreatePlan(CreateSchedulerPlanViewModel input);
        public Task<List<PresentationNotifierModel>> EditPlan(EditSchedulerPlanViewModel input);
        public Task<IPagedList<SchedulerPlanManagementViewModel>> GetAll(int pageNumber, int pageSize);
        public Task<IPagedList<SchedulerPlanManagementViewModel>> GetAll(PagedListRequestModel requestModel, string query);
        public Task<EditSchedulerPlanViewModel> GetEditData(string id);
        public Task<List<SchedulerPlanFilterViewModel>> GetFilterData(string key, string selected);
    }
}
