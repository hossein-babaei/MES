using MES.Application.Library.Enums;

namespace MES.Application.ViewModels.System
{
    public class SystemSecurityUserPermissionTypeViewModel
    {
        public long Id { get; set; }
        public SystemPermissionTypes Type { get; set; }
        public long UserPermissionId { get; set; }
        public string RowId { get; set; }
    }
}
