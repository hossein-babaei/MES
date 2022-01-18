namespace MES.Domain.Commands.System.SystemSubModule
{
    public class DeleteSystemSubModuleCommand : SystemSubModuleCommand
    {
        public DeleteSystemSubModuleCommand()
        {

        }

        public DeleteSystemSubModuleCommand(long id)
        {
            Id = id;
        }
    }
}
