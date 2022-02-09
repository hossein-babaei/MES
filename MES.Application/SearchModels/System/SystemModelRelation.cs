using MES.Application.Library.Attributes;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.System
{
    public class SystemModelRelation
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemModelRelations**ReferenceTable")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string ReferenceTable { get; set; }

        [Display(Name = "SystemModelRelations**ReferenceColumn")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string ReferenceColumn { get; set; }

        [Display(Name = "SystemModelRelations**ParentTable")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string ParentTable { get; set; }

        [Display(Name = "SystemModelRelations**ParentColumn")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string ParentColumn { get; set; }

        [Display(Name = "SystemModelRelations**SystemModelPropertyName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string SystemModelPropertyName { get; set; }

        [Required]
        [ForeignKey(nameof(SystemModel))]
        public long ReferenceTableId { get; set; }
        public SystemModel SystemModel { get; set; }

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
