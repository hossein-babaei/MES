using MES.Application.Library.Enums;

namespace MES.Application.ViewModels.System
{
    public class SystemSecurityRolePermissionTypeViewModel
    {
        public long Id { get; set; }
        public SystemPermissionTypes Type { get; set; }
        public long RolePermissionId { get; set; }
        public string RowId { get; set; }
    }
}
