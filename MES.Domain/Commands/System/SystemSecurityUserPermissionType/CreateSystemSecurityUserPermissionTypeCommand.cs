using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemSecurityUserPermissionType
{
    public class CreateSystemSecurityUserPermissionTypeCommand : SystemSecurityUserPermissionTypeCommand
    {
        public CreateSystemSecurityUserPermissionTypeCommand()
        {

        }

        public CreateSystemSecurityUserPermissionTypeCommand(SystemPermissionTypes type, long userPermissionId)
        {
            Type = type;
            UserPermissionId = userPermissionId;
        }
    }
}
