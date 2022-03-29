using MES.Application.ViewModels.Scheduler;
using MES.Domain.Commands.Scheduler.SchedulerActionPlan;
using MES.Domain.Models.Scheduler;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.Scheduler
{
    public interface ISchedulerActionPlanService : IService<SchedulerActionPlan, SchedulerActionPlanViewModel, CreateSchedulerActionPlanCommand, EditSchedulerActionPlanCommand, DeleteSchedulerActionPlanCommand>
    {
        public Task<IPagedList<SchedulerActionPlanManagementViewModel>> GetAll(int pageNumber, int pageSize);
        public Task<IPagedList<SchedulerActionPlanManagementViewModel>> GetAll(PagedListRequestModel requestModel, string query);
    }
}
