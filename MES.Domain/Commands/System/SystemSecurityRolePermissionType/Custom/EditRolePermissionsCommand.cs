using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;
using System.Collections.Generic;

namespace MES.Domain.Commands.System.SystemSecurityRolePermissionType.Custom
{
    public class EditRolePermissionsCommand : Command
    {
        public long Id { get; set; }
        public List<SystemPermissionTypes> PermissionTypes { get; set; }
    }
}
