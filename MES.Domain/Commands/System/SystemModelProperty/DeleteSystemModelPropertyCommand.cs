namespace MES.Domain.Commands.System.SystemModelProperty
{
    public class DeleteSystemModelPropertyCommand : SystemModelPropertyCommand
    {
        public DeleteSystemModelPropertyCommand()
        {

        }

        public DeleteSystemModelPropertyCommand(long id)
        {
            Id = id;
        }
    }
}
