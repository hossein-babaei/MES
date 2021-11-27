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
    public class WorkflowMessage
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "WorkflowMessage**CreateDateTime")]
        public DateTime CreateDateTime { get; set; } = DateTime.Now;

        [Display(Name = "WorkflowMessage**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "WorkflowMessage**MessageContent")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string MessageContent { get; set; }

        [Display(Name = "WorkflowMessage**Attachment")]
        public string Attachment { get; set; }

        [Display(Name = "WorkflowMessage**IsDone")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsDone { get; set; } = false;

        [Display(Name = "WorkflowMessage**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [EnumDataType(typeof(WorkflowMessageType))]
        public WorkflowMessageType Type { get; set; }

        [Display(Name = "WorkflowMessage**TreeId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string TreeId { get; set; }

        [Display(Name = "WorkflowMessage**RelatedMessage")]
        [ForeignKey(nameof(RelatedMessage))]
        public long? RelatedMessageId { get; set; }
        public WorkflowMessage RelatedMessage { get; set; }

        [Required]
        [Display(Name = "WorkflowMessage**WorkflowStepId")]
        [ForeignKey(nameof(WorkflowStep))]
        public long WorkflowStepId { get; set; }
        public WorkflowStep WorkflowStep { get; set; }

        public ICollection<WorkflowRecipient> Recipients { get; set; }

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
