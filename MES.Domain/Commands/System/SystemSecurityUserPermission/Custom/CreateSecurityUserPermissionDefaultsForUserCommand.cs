using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemSecurityUserPermission.Custom
{
    public class CreateSecurityUserPermissionDefaultsForUserCommand : Command
    {
        public string UserId { get; set; }
    }
}
