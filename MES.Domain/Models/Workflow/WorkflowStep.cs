using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.Workflow
{
    [Index(nameof(RowId), IsUnique = true)]
    public class WorkflowStep
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "WorkflowStep**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "WorkflowStep**StepSequence")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int StepSequence { get; set; }

        [Display(Name = "WorkflowStep**EntrySequence")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int EntrySequence { get; set; }

        [Display(Name = "WorkflowStep**ReturnToStepSequence")]
        public int? ReturnToStepSequence { get; set; }

        [Display(Name = "WorkflowStep**Status")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [EnumDataType(typeof(WorkflowStepStatus))]
        public WorkflowStepStatus Status { get; set; }

        [Required]
        [ForeignKey(nameof(WorkflowInfo))]
        [Display(Name = "WorkflowStep**WorkflowInfoId")]
        public long WorkflowInfoId { get; set; }
        public WorkflowInfo WorkflowInfo { get; set; }

        [Required]
        [ForeignKey(nameof(SystemFunction))]
        [Display(Name = "WorkflowStep**SystemFunction")]
        public long FunctionId { get; set; }
        public SystemFunction SystemFunction { get; set; }

        [ForeignKey(nameof(SystemRoute))]
        [Display(Name = "WorkflowStep**RouteId")]
        public long? RouteId { get; set; }
        public SystemRoute SystemRoute { get; set; }

        [ForeignKey(nameof(PreviousStep))]
        [Display(Name = "WorkflowStep**PreviousStepId")]
        public long? PreviousStepId { get; set; }
        public WorkflowStep PreviousStep { get; set; }

        [Display(Name = "WorkflowStep**CreateDateTime")]
        public DateTime CreateDateTime { get; set; } = DateTime.Now;

        [Required]
        [StringLength(450)]
        [ForeignKey(nameof(Creator))]
        [Display(Name = "WorkflowStep**CreatorId")]
        public string CreatorId { get; set; }
        public ApplicationUser Creator { get; set; }

        [StringLength(450)]
        [ForeignKey(nameof(Modifier))]
        [Display(Name = "WorkflowStep**ModifierId")]
        public string ModifierId { get; set; }
        public ApplicationUser Modifier { get; set; }

        public ICollection<WorkflowMessage> WorkflowMessages_WorkflowStepId { get; set; }
        public ICollection<WorkflowStepData> WorkflowStepDatas_WorkflowStepId { get; set; }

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
