using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemSecurityUserPermission
{
    public class SystemSecurityUserPermissionCommand : Command
    {
        public long Id { get; set; }
        public string UserId { get; set; }
        public long? ModuleId { get; set; }
        public long? SubModuleId { get; set; }
        public long? FunctionId { get; set; }
        public long? ModelId { get; set; }
        public long? ModelPropertyId { get; set; }
        public string RolePermissionType { get; set; }
    }
}
