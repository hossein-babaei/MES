using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemSecurityRolePermission
{
    public class SystemSecurityRolePermissionCommand : Command
    {
        public long Id { get; set; }
        public string RoleId { get; set; }
        public long? ModuleId { get; set; }
        public long? SubModuleId { get; set; }
        public long? FunctionId { get; set; }
        public long? ModelId { get; set; }
        public long? ModelPropertyId { get; set; }
        public string TreeId { get; set; }
    }
}
