using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemSecurityRolePermissionType
{
    public class SystemSecurityRolePermissionTypeCommand : Command
    {
        public long Id { get; set; }
        public SystemPermissionTypes Type { get; set; }
        public long RolePermissionId { get; set; }
    }
}
