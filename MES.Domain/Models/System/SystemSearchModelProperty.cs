using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.System
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemSearchModelProperty
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemSearchModelProperty**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Type { get; set; }

        [Display(Name = "SystemSearchModelProperty**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "SystemSearchModelProperty**RelationType")]
        [EnumDataType(typeof(SystemModelPropertyRelationType))]
        public SystemModelPropertyRelationType RelationType { get; set; } = SystemModelPropertyRelationType.None;

        [Display(Name = "SystemSearchModelProperty**LookupStatus")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool LookupStatus { get; set; } = false;

        [Display(Name = "SystemSearchModelProperty**LookupDisplayValue")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool LookupDisplayValue { get; set; } = false;

        [Required]
        [ForeignKey(nameof(SystemSearchModel))]
        public long SystemSearchModelId { get; set; }
        public SystemSearchModel SystemSearchModel { get; set; }

        [Required]
        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Timestamp]
        public byte[] RowVersion { get; set; } = new byte[] { (byte)DateTime.Now.Ticks };
    }
}
