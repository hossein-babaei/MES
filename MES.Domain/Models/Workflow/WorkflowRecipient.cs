using MES.Application.Library.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.Workflow
{
    [Index(nameof(RowId), IsUnique = true)]
    public class WorkflowRecipient
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "WorkflowRecipient**IsRead")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsRead { get; set; } = false;

        [Display(Name = "WorkflowRecipient**IsDeleted")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsDeleted { get; set; } = false;

        [Display(Name = "WorkflowRecipient**ReminderDateTime")]
        public DateTime? ReminderDateTime { get; set; }

        [Display(Name = "WorkflowRecipient**ReadDateTime")]
        public DateTime? ReadDateTime { get; set; }

        [Display(Name = "WorkflowRecipient**ReceiverUserId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [ForeignKey(nameof(ApplicationUser))]
        public string ReceiverUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        [Display(Name = "WorkflowRecipient**CategoryId")]
        [ForeignKey(nameof(MessageCategory))]
        public long? CategoryId { get; set; }
        public WorkflowMessageCategory MessageCategory { get; set; }

        [Display(Name = "WorkflowRecipient**MessageId")]
        [ForeignKey(nameof(WorkflowMessage))]
        public long MessageId { get; set; }
        public WorkflowMessage WorkflowMessage { get; set; }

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
