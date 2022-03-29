using MES.Application.Library.Enums;

namespace MES.Domain.Commands.Scheduler.SchedulerAction
{
    public class EditSchedulerActionCommand : SchedulerActionCommand
    {
        public EditSchedulerActionCommand()
        {

        }

        public EditSchedulerActionCommand(long id, string baseUrl, string actionName, string queryString, bool isActive, bool isSystemic, SchedulerActionTypes actionType, string userId)
        {
            Id = id;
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
