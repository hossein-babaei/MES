using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Scheduler.SchedulerAction.Custom
{
    public class EditSchedulerCustomCommand : Command
    {
        public string RowId { get; set; }
        public string SelectedPlansId { get; set; }
        public string BaseUrl { get; set; }
        public string ActionName { get; set; }
        public string QueryString { get; set; }
        public bool IsActive { get; set; } = false;
        public bool IsSystemic { get; set; } = false;
        public SchedulerActionTypes ActionType { get; set; } = SchedulerActionTypes.ApiCall;
    }
}
