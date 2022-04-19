using MES.Application.Library.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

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
        public string TreeId { get; set; }
        public string RowId { get; set; }
    }

    public class SecurityRolePermissionTreeViewModel
    {
        [Display(Name = "SecurityRolePermissionTreeViewModel**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Title { get; set; }

        [Display(Name = "SecurityRolePermissionTreeViewModel**Id")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long Id { get; set; }

        [Display(Name = "SecurityRolePermissionTreeViewModel**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public PermissionVMRelationType Type { get; set; } // PermissionVMRelationType

        [Display(Name = "SecurityRolePermissionTreeViewModel**ParentId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long? ParentId { get; set; }

        [Display(Name = "SecurityRolePermissionTreeViewModel**PermissionTypes")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public List<SystemPermissionTypes> PermissionTypes { get; set; }

        public long ItemId { get; set; }
        public bool IsVisible { get; set; }
        public bool IsExpanded { get; set; }
        public int LevelNo { get; set; }
        public bool HasChild { get; set; }
        public int ChildCount { get; set; }
        public string TreeId { get; set; }
        public bool IsChanged { get; set; } = false;
    }
}
