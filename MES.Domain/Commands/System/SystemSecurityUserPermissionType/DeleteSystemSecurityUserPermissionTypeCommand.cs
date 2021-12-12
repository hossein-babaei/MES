namespace MES.Domain.Commands.System.SystemSecurityUserPermissionType
{
    public class DeleteSystemSecurityUserPermissionTypeCommand : SystemSecurityUserPermissionTypeCommand
    {
        public DeleteSystemSecurityUserPermissionTypeCommand()
        {

        }

        public DeleteSystemSecurityUserPermissionTypeCommand(long id)
        {
            Id = id;
        }
    }
}
