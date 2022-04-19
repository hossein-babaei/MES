namespace MES.Domain.Commands.System.SystemSecurityRolePermission
{
    public class DeleteSystemSecurityRolePermissionCommand : SystemSecurityRolePermissionCommand
    {
        public DeleteSystemSecurityRolePermissionCommand()
        {

        }

        public DeleteSystemSecurityRolePermissionCommand(long id)
        {
            Id = id;
        }
    }
}
