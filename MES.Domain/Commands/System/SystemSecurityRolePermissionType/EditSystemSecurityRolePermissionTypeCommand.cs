using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemSecurityRolePermissionType
{
    public class EditSystemSecurityRolePermissionTypeCommand : SystemSecurityRolePermissionTypeCommand
    {
        public EditSystemSecurityRolePermissionTypeCommand()
        {

        }

        public EditSystemSecurityRolePermissionTypeCommand(long id, SystemPermissionTypes type, long rolePermissionId)
        {
            Id = id;
            Type = type;
            RolePermissionId = RolePermissionId;
        }
    }
}
