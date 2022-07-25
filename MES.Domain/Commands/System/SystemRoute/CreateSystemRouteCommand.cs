using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemRoute
{
    public class CreateSystemRouteCommand : SystemRouteCommand
    {
        public CreateSystemRouteCommand()
        {

        }

        public CreateSystemRouteCommand(string controllerName, string actionName, string queryString, string displayName, SystemRouteTypes type, long? functionId, long? systemTranslateId)
        {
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
