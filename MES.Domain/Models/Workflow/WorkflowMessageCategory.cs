using MES.Application.Library.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.Workflow
{
    [Index(nameof(RowId), IsUnique = true)]
    public class WorkflowMessageCategory
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "WorkflowMessageCategory**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Required]
        [StringLength(450)]
        [ForeignKey(nameof(ApplicationUser))]
        [Display(Name = "WorkflowMessageCategory**UserId")]
        public string UserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public ICollection<WorkflowRecipient> WorkflowRecipients_CategoryId { get; set; }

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
