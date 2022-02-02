using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemDatabaseView
{
    public class CreateSystemDatabaseViewCommand : SystemDatabaseViewCommand
    {
        public CreateSystemDatabaseViewCommand()
        {

        }

        public CreateSystemDatabaseViewCommand(string viewName, string viewCommand, SystemDatabaseViewType viewType)
        {
            ViewName = viewName;
            ViewCommand = viewCommand;
            ViewType = viewType;
        }
    }
}
