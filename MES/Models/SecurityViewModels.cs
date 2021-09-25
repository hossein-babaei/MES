using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations;

namespace MES.Mvc.Models
{
    public class UsersInRoleVM
    {
        public string Id { get; set; }
        public string Fullname { get; set; }
    }

    public class RoleVM
    {
        public string Id { get; set; }

        [Display(Name = "RoleVM**Name")]
        public string Name { get; set; }

        [Display(Name = "RoleVM**Selected")]
        public bool Selected { get; set; }
    }

    public class SecurityRouteDataGridVM
    {
        [Display(Name = "SecurityRouteDataGridVM**ControllerName")]
        public string ControllerName { get; set; }

        [Display(Name = "SecurityRouteDataGridVM**ActionName")]
        public string ActionName { get; set; }

        [Display(Name = "SecurityRouteDataGridVM**QueryString")]
        public string QueryString { get; set; }

        [Display(Name = "SecurityRouteDataGridVM**DisplayName")]
        public string DisplayName { get; set; }

        [Display(Name = "SecurityRouteDataGridVM**Type")]
        [EnumDataType(typeof(SystemRouteTypes))]
        public SystemRouteTypes Type { get; set; }

        [Display(Name = "SecurityRouteDataGridVM**RelatedFunctionTitle")]
        public string RelatedFunctionTitle { get; set; }

        [Display(Name = "SecurityRouteDataGridVM**RowId")]
        public string RowId { get; set; }
    }

    public class SecurityAccess
    {
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string QueryString { get; set; }
    }

    public class CreateSecurityPermissionVM
    {
        [Display(Name = "CreateSecurityPermissionVM**ItemId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ItemId { get; set; } // role or user id

        public string SelectedItems { get; set; }
    }

    public class CreateSecurityPermissionTreeVM
    {
        [Display(Name = "CreateSecurityPermissionTreeVM**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Title { get; set; }

        [Display(Name = "CreateSecurityPermissionTreeVM**Id")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long Id { get; set; }

        [Display(Name = "CreateSecurityPermissionTreeVM**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte Type { get; set; } // PermissionVMRelationType

        [Display(Name = "CreateSecurityPermissionTreeVM**ParentId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long? ParentId { get; set; }

        [Display(Name = "CreateSecurityPermissionTreeVM**PermissionTypes")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string PermissionTypes{ get; set; }

        public long ItemId { get; set; }
        public bool expanded { get; set; }
    }

    public class CreateSecurityUserPermissionTreeVM
    {
        [Display(Name = "CreateSecurityUserPermissionTreeVM**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Title { get; set; }

        [Display(Name = "CreateSecurityUserPermissionTreeVM**Id")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long Id { get; set; }

        [Display(Name = "CreateSecurityUserPermissionTreeVM**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte Type { get; set; } // PermissionVMRelationType

        [Display(Name = "CreateSecurityUserPermissionTreeVM**ParentId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long? ParentId { get; set; }

        [Display(Name = "CreateSecurityUserPermissionTreeVM**PermissionTypes")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string PermissionTypes { get; set; }

        [Display(Name = "CreateSecurityUserPermissionTreeVM**RolePermissionType")]
        public string RolePermissionType { get; set; }

        public long ItemId { get; set; }

        public string UserId { get; set; }

        public bool expanded { get; set; }
    }

    public class EditSecurityPermissionVM
    {
        [Required]
        public string RowId { get; set; }

        [Display(Name = "EditSecurityPermissionVM**ItemId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ItemId { get; set; } // role or user id

        public string SelectedItems { get; set; }
    }

    public class EditSecurityPermissionTreeVM
    {

        [Display(Name = "EditSecurityPermissionTreeVM**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Title { get; set; }

        [Display(Name = "EditSecurityPermissionTreeVM**Id")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long Id { get; set; }

        [Display(Name = "EditSecurityPermissionTreeVM**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte Type { get; set; } // PermissionVMRelationType

        [Display(Name = "EditSecurityPermissionTreeVM**ParentId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long? ParentId { get; set; }

        [Display(Name = "EditSecurityPermissionTreeVM**PermissionTypeTitle")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string PermissionTypeTitle { get; set; } // title of permission type
    }
}
