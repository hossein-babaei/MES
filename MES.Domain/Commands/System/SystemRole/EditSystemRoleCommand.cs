namespace MES.Domain.Commands.System.SystemRole
{
    public class EditSystemRoleCommand : SystemRoleCommand
    {
        public EditSystemRoleCommand()
        {

        }

        public EditSystemRoleCommand(string id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
