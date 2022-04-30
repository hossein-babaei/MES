using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Interfaces.Scheduler;
using MES.Domain.Models.Scheduler;
using MES.Infra.Data.Base;
using System.Collections.Generic;

namespace MES.Infra.Data.Repository.Scheduler
{
    public class SchedulerActionPlanRepository : Repository<SchedulerActionPlan>, ISchedulerActionPlanRepository
    {
        public SchedulerActionPlanRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private List<PresentationNotifierModel> Validation(CommandType commandType, SchedulerActionPlan SchedulerActionPlan)
        {
           return new List<PresentationNotifierModel>();
        }
    }
}
