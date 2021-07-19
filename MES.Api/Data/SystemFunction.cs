using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Api.Data
{
    [Index(nameof(RowId))]
    public class SystemFunction
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemFunction**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "SystemFunction**TableName")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string TableName { get; set; }

        [Display(Name = "SystemFunction**TableId")]
        public long? TableId { get; set; }

        //[Display(Name = "SystemFunction**Url")]
        //[Required(ErrorMessage = "Filling {0} is required.")]
        //public string Url { get; set; }

        [Display(Name = "SystemFunction**Code")]
        [StringLength(8, MinimumLength = 4, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Code { get; set; }

        [Display(Name = "SystemFunction**Predecessor")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int Predecessor { get; set; } = 0;

        public DateTime CreateDate { get; set; } = DateTime.Now;

        public DateTime? LastModifiedDate { get; set; }

        public string CreatorId { get; set; }

        [ForeignKey(nameof(SystemSubModule))]
        [Display(Name = "SystemFunction**SubModule")]
        public long SubModuleId { get; set; }
        public SystemSubModule SystemSubModule { get; set; }

        public ICollection<SystemSecurityUserPermission> SystemSecurityUserPermissions { get; set; }
        public ICollection<SystemSecurityRolePermission> SystemSecurityRolePermissions { get; set; }

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
