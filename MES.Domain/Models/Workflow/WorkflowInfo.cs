using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.Workflow
{
    [Index(nameof(RowId))]
    public class WorkflowInfo
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "WorkflowInfo**Sequence")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long Sequence { get; set; }

        [Display(Name = "WorkflowInfo**CreateDateTime")]
        public DateTime CreateDateTime { get; set; } = DateTime.Now;

        [Display(Name = "WorkflowInfo**LastModifiedDateTime")]
        public DateTime LastModifiedDateTime { get; set; } = DateTime.Now;

        [Required]
        [StringLength(450)]
        [ForeignKey(nameof(Creator))]
        [Display(Name = "WorkflowInfo**CreatorId")]
        public string CreatorId { get; set; }
        public ApplicationUser Creator { get; set; }

        [Required]
        [StringLength(450)]
        [ForeignKey(nameof(Modifier))]
        [Display(Name = "WorkflowInfo**ModifierId")]
        public string ModifierUserId { get; set; }
        public ApplicationUser Modifier { get; set; }

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
