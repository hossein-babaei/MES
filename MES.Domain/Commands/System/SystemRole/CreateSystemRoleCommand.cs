namespace MES.Domain.Commands.System.SystemRole
{
    public class CreateSystemRoleCommand : SystemRoleCommand
    {
        public CreateSystemRoleCommand()
        {

        }

        public CreateSystemRoleCommand(string name)
        {
            Name = name;
        }
    }
}
