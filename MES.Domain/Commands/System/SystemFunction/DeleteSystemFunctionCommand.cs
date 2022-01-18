namespace MES.Domain.Commands.System.SystemFunction
{
    public class DeleteSystemFunctionCommand : SystemFunctionCommand
    {
        public DeleteSystemFunctionCommand()
        {

        }

        public DeleteSystemFunctionCommand(long id)
        {
            Id = id;
        }
    }
}
