namespace MES.Domain.Commands.System.SystemRole
{
    public class DeleteSystemRoleCommand : SystemRoleCommand
    {
        public DeleteSystemRoleCommand()
        {

        }

        public DeleteSystemRoleCommand(string id)
        {
            Id = id;
        }
    }
}
