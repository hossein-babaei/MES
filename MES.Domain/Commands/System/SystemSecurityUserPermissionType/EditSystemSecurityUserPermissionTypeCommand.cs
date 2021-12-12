using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemSecurityUserPermissionType
{
    public class EditSystemSecurityUserPermissionTypeCommand : SystemSecurityUserPermissionTypeCommand
    {
        public EditSystemSecurityUserPermissionTypeCommand()
        {

        }

        public EditSystemSecurityUserPermissionTypeCommand(long id, SystemPermissionTypes type, long userPermissionId)
        {
            Id = id;
            Type = type;
            UserPermissionId = userPermissionId;
        }
    }
}
