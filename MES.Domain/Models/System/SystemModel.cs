using MES.Application.Library.Attributes;
using MES.Domain.Models.System;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Domain.Models
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemModel
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemModel**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "SystemModel**Path")]
        [StringLength(256, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Path { get; set; }

        [Display(Name = "SystemModel**Path")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Namespace { get; set; }

        public bool IsSystemic { get; set; }

        [StringLength(128)]
        public string DefaultSelectedProperty { get; set; }

        public ICollection<SystemModelProperty> Properties_SystemModelId { get; set; }
        public ICollection<SystemModelSearchDefault> SearchDefaults_SystemModelId { get; set; }
        public ICollection<SystemModelRelation> SystemModelRelations_ReferenceTableId { get; set; }
        public ICollection<SystemFunctionModel> systemFunctionModels_SystemModelId { get; set; }
        public ICollection<SystemSecurityUserPermission> SystemSecurityUserPermissions_ModelId { get; set; }
        public ICollection<SystemSecurityRolePermission> SystemSecurityRolePermissions_ModelId { get; set; }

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
