using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Interfaces.Scheduler;
using MES.Domain.Models.Scheduler;
using MES.Infra.Data.Base;
using System.Collections.Generic;

namespace MES.Infra.Data.Repository.Scheduler
{
    public class SchedulerPlanRepository : Repository<SchedulerPlan>, ISchedulerPlanRepository
    {
        public SchedulerPlanRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private List<PresentationNotifierModel> Validation(CommandType commandType, SchedulerPlan SchedulerPlan)
        {
           return new List<PresentationNotifierModel>();
        }
    }
}
