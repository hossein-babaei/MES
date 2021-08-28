using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Domain.Models
{
    [Index(nameof(RowId))]
    public class SystemModule
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemModule**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "SystemModule**ShortName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(8, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string ShortName { get; set; }

        [Display(Name = "SystemModule**Code")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(8, MinimumLength = 4, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Code { get; set; }
            
        public ICollection<SystemSubModule> SubModules { get; set; }

        public ICollection<SystemSecurityUserPermission> SystemSecurityUserPermissions_ModuleId { get; set; }
        public ICollection<SystemSecurityRolePermission> SystemSecurityRolePermissions_ModuleId { get; set; }

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
