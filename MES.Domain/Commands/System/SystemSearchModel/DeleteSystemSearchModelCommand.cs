namespace MES.Domain.Commands.System.SystemSearchModel
{
    public class DeleteSystemSearchModelCommand : SystemSearchModelCommand
    {
        public DeleteSystemSearchModelCommand()
        {

        }

        public DeleteSystemSearchModelCommand(long id)
        {
            Id = id;
        }
    }
}
