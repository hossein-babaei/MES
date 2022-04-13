using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations.Schema;
using MES.Application.Library.Attributes;
using System.Collections.Generic;

namespace MES.Domain.Models
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemModelProperty
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemModelProperty**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Type { get; set; }

        [Display(Name = "SystemModelProperty**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "SystemModelProperty**RelationType")]
        [EnumDataType(typeof(SystemModelPropertyRelationType))]
        public SystemModelPropertyRelationType RelationType { get; set; } = SystemModelPropertyRelationType.None;

        [Required]
        [ForeignKey(nameof(SystemModel))]
        public long SystemModelId { get; set; }
        public SystemModel SystemModel { get; set; }

        public ICollection<SystemSecurityUserPermission> SystemSecurityUserPermissions_ModelPropertyId { get; set; }
        public ICollection<SystemSecurityRolePermission> SystemSecurityRolePermissions_ModelPropertyId { get; set; }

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
