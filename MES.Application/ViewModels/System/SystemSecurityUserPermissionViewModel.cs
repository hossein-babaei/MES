using System.ComponentModel.DataAnnotations;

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

    public class SystemSecurityUserPermissionTreeViewModel
    {
        [Display(Name = "SystemSecurityUserPermissionTreeViewModel**Title")]
        public string Title { get; set; }

        [Display(Name = "SystemSecurityUserPermissionTreeViewModel**Id")]
        public long Id { get; set; }

        [Display(Name = "SystemSecurityUserPermissionTreeViewModel**Type")]
        public byte Type { get; set; } // PermissionVMRelationType

        [Display(Name = "SystemSecurityUserPermissionTreeViewModel**ParentId")]
        public long? ParentId { get; set; }

        [Display(Name = "SystemSecurityUserPermissionTreeViewModel**PermissionTypes")]
        public string PermissionTypes { get; set; }

        [Display(Name = "SystemSecurityUserPermissionTreeViewModel**RolePermissionType")]
        public string RolePermissionType { get; set; }

        public long ItemId { get; set; }

        public string UserId { get; set; }

        public bool IsVisible { get; set; }

        public bool IsExpanded { get; set; }

        public int LevelNo { get; set; }

        public bool HasChild { get; set; }

        public string TreeId { get; set; }
        public bool IsChanged { get; set; } = false;
    }
}
