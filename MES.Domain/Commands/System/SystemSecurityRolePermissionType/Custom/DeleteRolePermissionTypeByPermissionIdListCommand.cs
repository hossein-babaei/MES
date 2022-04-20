using MES.Domain.Core.Commands;
using System.Collections.Generic;

namespace MES.Domain.Commands.System.SystemSecurityRolePermissionType.Custom
{
    public class DeleteRolePermissionTypeByPermissionIdListCommand : Command
    {
        public List<long> PermissionIds { get; set; }
    }
}
