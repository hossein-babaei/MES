namespace MES.Domain.Commands.System.SystemModel
{
    public class DeleteSystemModelCommand : SystemModelCommand
    {
        public DeleteSystemModelCommand()
        {

        }

        public DeleteSystemModelCommand(long id)
        {
            Id = id;
        }
    }
}
