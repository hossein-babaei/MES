using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemSecurityUserPermissionType.Custom
{
    public class EditUserPermissionsCommand : Command
    {
        public long Id { get; set; }
        public string PermissionTypes { get; set; }
    }
}
