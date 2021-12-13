using MES.Domain.Core.Commands;
using System.Collections.Generic;

namespace MES.Domain.Commands.System.SystemSecurityUserPermissionType.Custom
{
    public class DeleteUserPermissionTypeByPermissionIdListCommand : Command
    {
        public List<long> PermissionIds { get; set; }
    }
}
