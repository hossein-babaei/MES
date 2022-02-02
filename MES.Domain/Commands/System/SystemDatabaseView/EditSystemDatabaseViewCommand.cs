using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemDatabaseView
{
    public class EditSystemDatabaseViewCommand : SystemDatabaseViewCommand
    {
        public EditSystemDatabaseViewCommand()
        {

        }

        public EditSystemDatabaseViewCommand(long id, string viewName, string viewCommand, SystemDatabaseViewType viewType)
        {
            Id = id;
            ViewName = viewName;
            ViewCommand = viewCommand;
            ViewType = viewType;
        }
    }
}
