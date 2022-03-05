using MES.Application.Library.Enums;
using MES.Domain.Interfaces.Scheduler;
using MES.Domain.Models.Scheduler;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.Scheduler
{
    public class SchedulerActionRepository : Repository<SchedulerAction>, ISchedulerActionRepository
    {
        public SchedulerActionRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, SchedulerAction SchedulerAction)
        {
            return true;
        }
    }
}
