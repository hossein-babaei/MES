using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Domain.Models.System
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemSearchModel
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemSearchModel**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "SystemSearchModel**Path")]
        [StringLength(256, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Path { get; set; }

        [Display(Name = "SystemSearchModel**Path")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Namespace { get; set; }

        [StringLength(128)]
        public string DefaultSelectedProperty { get; set; }

        [Display(Name = "SystemSearchModel**SearchPath")]
        public string SearchPath { get; set; }

        [Display(Name = "SystemSearchModel**AutoCompletePath")]
        public string AutoCompletePath { get; set; }

        [Display(Name = "SystemSearchModel**RelatedDomainModelName")]
        public string RelatedDomainModelName { get; set; }

        public ICollection<SystemSearchModelProperty> Properties_SystemSearchModelId { get; set; }

        [Required]
        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Timestamp]
        public byte[] RowVersion { get; set; } = new byte[] { (byte)DateTime.Now.Ticks };
    }
}
