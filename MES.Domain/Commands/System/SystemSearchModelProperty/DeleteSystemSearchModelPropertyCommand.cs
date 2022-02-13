namespace MES.Domain.Commands.System.SystemSearchModelProperty
{
    public class DeleteSystemSearchModelPropertyCommand : SystemSearchModelPropertyCommand
    {
        public DeleteSystemSearchModelPropertyCommand()
        {

        }

        public DeleteSystemSearchModelPropertyCommand(long id)
        {
            Id = id;
        }
    }
}
