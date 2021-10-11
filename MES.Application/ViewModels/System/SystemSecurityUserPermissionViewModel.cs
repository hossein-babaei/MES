namespace MES.Application.ViewModels.System
{
    public class SystemSecurityUserPermissionViewModel
    {
        public long Id { get; set; }
        public string UserId { get; set; }
        public long? ModuleId { get; set; }
        public long? SubModuleId { get; set; }
        public long? FunctionId { get; set; }
        public long? ParentId { get; set; }
        public string RolePermissionType { get; set; }
        public string RowId { get; set; }
    }
}
