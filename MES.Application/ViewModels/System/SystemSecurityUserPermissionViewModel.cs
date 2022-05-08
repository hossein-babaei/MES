using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System.Collections.Generic;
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
        public long? ModelId { get; set; }
        public long? ModelPropertyId { get; set; }
        public long? ParentId { get; set; }
        public string RolePermissionType { get; set; }
        public string RowId { get; set; }
    }


    public class SystemSecurityUserPermissionForBuildSecurityTreeViewModel
    {
        public long Id { get; set; }
        public long? FunctionId { get; set; }
        public long? ModelId { get; set; }
        public long? ModelPropertyId { get; set; }
        public long? ParentId { get; set; }
        public string RolePermissionType { get; set; }
        public List<SystemPermissionTypes> Types { get; set; }
    }

    public class SystemSecurityUserPermissionTreeViewModel
    {
        //public SystemSecurityUserPermissionTreeViewModel ShallowCopy()
        //{
            
        //    return (SystemSecurityUserPermissionTreeViewModel)this.MemberwiseClone();
        //}

        [Display(Name = "SystemSecurityUserPermissionTreeViewModel**Title")]
        public string Title { get; set; }

        [Display(Name = "SystemSecurityUserPermissionTreeViewModel**Subtitle")]
        public string Subtitle { get; set; }

        [Display(Name = "SystemSecurityUserPermissionTreeViewModel**Id")]
        public long Id { get; set; }

        [IgnoreProperty]
        [Display(Name = "SystemSecurityUserPermissionTreeViewModel**Type")]
        public PermissionVMRelationType Type { get; set; } // PermissionVMRelationType

        [IgnoreProperty]
        [Display(Name = "SystemSecurityUserPermissionTreeViewModel**ParentId")]
        public long? ParentId { get; set; }

        [Display(Name = "SystemSecurityUserPermissionTreeViewModel**PermissionTypes")]
        [EnumDataType(typeof(SystemPermissionTypes))]
        public List<SystemPermissionTypes> PermissionTypes { get; set; }

        [Display(Name = "SystemSecurityUserPermissionTreeViewModel**RolePermissionType")]
        [EnumDataType(typeof(SystemPermissionTypes))]
        public List<SystemPermissionTypes> RolePermissionType { get; set; }

        [IgnoreProperty]
        public string RolePermissionTypeString { get; set; }

        [IgnoreProperty]
        public long ItemId { get; set; }

        [IgnoreProperty]
        public string UserId { get; set; }

        [IgnoreProperty]
        public bool IsVisible { get; set; }

        [IgnoreProperty]
        public bool IsExpanded { get; set; }

        [IgnoreProperty]
        public int LevelNo { get; set; }

        [IgnoreProperty]
        public bool HasChild { get; set; }

        [IgnoreProperty]
        public int ChildCount { get; set; }

        [IgnoreProperty]
        public string TreeId { get; set; }

        [IgnoreProperty]
        public bool IsChanged { get; set; } = false;
    }
}
