namespace MES.Domain.Commands.System.SystemFunctionModel
{
    public class DeleteSystemFunctionModelCommand : SystemFunctionModelCommand
    {
        public DeleteSystemFunctionModelCommand()
        {

        }

        public DeleteSystemFunctionModelCommand(long id)
        {
            Id = id;
        }
    }
}
