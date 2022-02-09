using MES.Application.Library.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.System
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemMail
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemMail**Subject")]
        [StringLength(256, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Subject { get; set; }

        [Display(Name = "SystemMail**MailContent")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string MailContent { get; set; }

        [Display(Name = "SystemMail**SendDateTime")]
        public DateTime SendDateTime { get; set; } = DateTime.Now;

        [Display(Name = "SystemMail**Attachment")]
        public string Attachment { get; set; }

        [Display(Name = "SystemMail**Route")]
        public string Route { get; set; }

        [Display(Name = "SystemMail**SenderUserId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(450)]
        [ForeignKey(nameof(ApplicationUser))]
        public string SenderUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public ICollection<SystemMailReceivers> SystemMailReceivers_SystemMailId { get; set; }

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
