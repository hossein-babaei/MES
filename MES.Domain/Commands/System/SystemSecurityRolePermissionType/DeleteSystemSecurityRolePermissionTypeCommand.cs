namespace MES.Domain.Commands.System.SystemSecurityRolePermissionType
{
    public class DeleteSystemSecurityRolePermissionTypeCommand : SystemSecurityRolePermissionTypeCommand
    {
        public DeleteSystemSecurityRolePermissionTypeCommand()
        {

        }

        public DeleteSystemSecurityRolePermissionTypeCommand(long id)
        {
            Id = id;
        }
    }
}
