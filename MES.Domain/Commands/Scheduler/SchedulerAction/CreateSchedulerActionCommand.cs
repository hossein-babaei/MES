using MES.Application.Library.Enums;

namespace MES.Domain.Commands.Scheduler.SchedulerAction
{
    public class CreateSchedulerActionCommand : SchedulerActionCommand
    {
        public CreateSchedulerActionCommand()
        {

        }

        public CreateSchedulerActionCommand(string baseUrl, string actionName, string queryString, bool isActive, bool isSystemic, SchedulerActionTypes actionType, string userId)
        {
            BaseUrl = baseUrl;
            ActionName = actionName;
            QueryString = queryString;
            IsActive = isActive;
            IsSystemic = isSystemic;
            ActionType = actionType;
            UserId = userId;
        }
    }
}
