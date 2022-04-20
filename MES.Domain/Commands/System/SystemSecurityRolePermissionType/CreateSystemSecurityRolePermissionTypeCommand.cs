using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemSecurityRolePermissionType
{
    public class CreateSystemSecurityRolePermissionTypeCommand : SystemSecurityRolePermissionTypeCommand
    {
        public CreateSystemSecurityRolePermissionTypeCommand()
        {

        }

        public CreateSystemSecurityRolePermissionTypeCommand(SystemPermissionTypes type, long rolePermissionId)
        {
            Type = type;
            RolePermissionId = rolePermissionId;
        }
    }
}
