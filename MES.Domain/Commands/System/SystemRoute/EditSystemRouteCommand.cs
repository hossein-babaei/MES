using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemRoute
{
    public class EditSystemRouteCommand : SystemRouteCommand
    {
        public EditSystemRouteCommand()
        {

        }

        public EditSystemRouteCommand(long id, string controllerName, string actionName, string queryString, string displayName, SystemRouteTypes type, long? functionId, long? systemTranslateId)
        {
            Id = id;
            ControllerName = controllerName;
            ActionName = actionName;
            QueryString = queryString;
            DisplayName = displayName;
            Type = type;
            FunctionId = functionId;
            SystemTranslateId = systemTranslateId;
        }
    }
}
