using MES.Application.Library.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    [Index(nameof(RowId), IsUnique = true)]
    [Index(nameof(RoleId))]
    [Index(nameof(FunctionId))]
    public class SystemSecurityRolePermission
    {
        [Key]
        public long Id { get; set; }
     
        [StringLength(450)]
        [Required]
        [ForeignKey(nameof(ApplicationRole))]
        public string RoleId { get; set; }
        public ApplicationRole ApplicationRole { get; set; }

        [ForeignKey(nameof(SystemModule))]
        public long? ModuleId { get; set; }
        public SystemModule SystemModule { get; set; }

        [ForeignKey(nameof(SystemSubModule))]
        public long? SubModuleId { get; set; }
        public SystemSubModule SystemSubModule { get; set; }

        [ForeignKey(nameof(SystemFunction))]
        public long? FunctionId { get; set; }
        public SystemFunction SystemFunction { get; set; }

        [ForeignKey(nameof(Parent))]
        public long? ParentId { get; set; }
        public SystemSecurityRolePermission Parent { get; set; }

        /* public string PermissionType { get; set; }*/ //(byte)SystemPermissionTypes.Deny;

        public ICollection<SystemSecurityRolePermissionType> Types_RolePermissionId { get; set; }

        [Required]
        [IgnoreProperty]
        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [IgnoreProperty]
        [Timestamp]
        public byte[] RowVersion { get; set; } = new byte[] { (byte)DateTime.Now.Ticks };
    }
}
