namespace MES.Domain.Commands.System.SystemSecurityUserPermission
{
    public class DeleteSystemSecurityUserPermissionCommand : SystemSecurityUserPermissionCommand
    {
        public DeleteSystemSecurityUserPermissionCommand()
        {

        }

        public DeleteSystemSecurityUserPermissionCommand(long id)
        {
            Id = id;
        }
    }
}
