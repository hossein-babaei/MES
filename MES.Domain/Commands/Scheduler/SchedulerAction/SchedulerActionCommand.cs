using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Scheduler.SchedulerAction
{
    public class SchedulerActionCommand : Command
    {
        public long Id { get; set; }
        public string BaseUrl { get; set; }
        public string ActionName { get; set; }
        public string QueryString { get; set; }
        public bool IsActive { get; set; }
        public bool IsSystemic { get; set; }
        public SchedulerActionTypes ActionType { get; set; }
        public string UserId { get; set; }
    }
}
