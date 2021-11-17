using MES.Application.Library.Attributes;
using MES.Domain.Models.Workflow;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.WorkflowProcess
{
    [Index(nameof(RowId), IsUnique = true)]
    public class WorkflowProcessTemplate
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "WorkflowProcessTemplate**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Title { get; set; }

        [Display(Name = "WorkflowProcessTemplate**CreateDateTime")]
        public DateTime CreateDateTime { get; set; } = DateTime.Now;

        [Display(Name = "WorkflowProcessTemplate**LastModifiedDateTime")]
        public DateTime LastModifiedDateTime { get; set; } = DateTime.Now;

        [Required]
        [StringLength(450)]
        [ForeignKey(nameof(Creator))]
        [Display(Name = "WorkflowProcessTemplate**CreatorId")]
        public string CreatorId { get; set; }
        public ApplicationUser Creator { get; set; }

        [StringLength(450)]
        [ForeignKey(nameof(Modifier))]
        [Display(Name = "WorkflowProcessTemplate**ModifierId")]
        public string ModifierUserId { get; set; }
        public ApplicationUser Modifier { get; set; }

        public WorkflowTempInfo WorkflowTempInfo_WorkflowProcessTemplateId { get; set; }
        public ICollection<WorkflowInfo> Workflow_WorkFlowProcessTemplateId { get; set; }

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
