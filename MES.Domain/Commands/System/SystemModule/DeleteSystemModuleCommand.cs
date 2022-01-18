namespace MES.Domain.Commands.System.SystemModule
{
    public class DeleteSystemModuleCommand : SystemModuleCommand
    {
        public DeleteSystemModuleCommand()
        {

        }

        public DeleteSystemModuleCommand(long id)
        {
            Id = id;  
        }
    }
}
