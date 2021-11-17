using MES.Application.Library.Attributes;
using MES.Domain.Models.WorkflowProcess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.Workflow
{
    [Index(nameof(RowId), IsUnique = true)]
    public class WorkflowInfo
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "WorkflowInfo**CreateDateTime")]
        public DateTime CreateDateTime { get; set; } = DateTime.Now;

        [Display(Name = "WorkflowInfo**LastModifiedDateTime")]
        public DateTime LastModifiedDateTime { get; set; } = DateTime.Now;

        [Display(Name = "WorkflowInfo**IsClosed")]
        public bool IsClosed { get; set; } = false;

        [Required]
        [ForeignKey(nameof(WorkflowProcessTemplate))]
        [Display(Name = "WorkflowInfo**WorkflowProcessTemplateId")]
        public long WorkflowProcessTemplateId { get; set; }
        public WorkflowProcessTemplate WorkflowProcessTemplate { get; set; }

        [Required]
        [StringLength(450)]
        [ForeignKey(nameof(Creator))]
        [Display(Name = "WorkflowInfo**CreatorId")]
        public string CreatorId { get; set; }
        public ApplicationUser Creator { get; set; }

        [StringLength(450)]
        [ForeignKey(nameof(Modifier))]
        [Display(Name = "WorkflowInfo**ModifierId")]
        public string ModifierUserId { get; set; }
        public ApplicationUser Modifier { get; set; }

        public WorkflowTempInfo WorkflowTempInfo_WorkflowInfoId { get; set; }
        public ICollection<WorkflowStep> WorkflowSteps_WorkflowInfoId { get; set; }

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
