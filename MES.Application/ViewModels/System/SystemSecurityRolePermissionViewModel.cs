namespace MES.Application.ViewModels.System
{
    public class SystemSecurityRolePermissionViewModel
    {
        public long Id { get; set; }
        public string RoleId { get; set; }
        public long? ModuleId { get; set; }
        public long? SubModuleId { get; set; }
        public long? FunctionId { get; set; }
        public long? ModelId { get; set; }
        public long? ModelPropertyId { get; set; }
        public long? ParentId { get; set; }
        public string RowId { get; set; }
    }
}
