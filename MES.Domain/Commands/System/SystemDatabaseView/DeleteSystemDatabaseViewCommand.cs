namespace MES.Domain.Commands.System.SystemDatabaseView
{
    public class DeleteSystemDatabaseViewCommand : SystemDatabaseViewCommand
    {
        public DeleteSystemDatabaseViewCommand()
        {

        }

        public DeleteSystemDatabaseViewCommand(long id)
        {
            Id = id;
        }
    }
}
