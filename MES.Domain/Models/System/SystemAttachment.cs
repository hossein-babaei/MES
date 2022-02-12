using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.System
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemAttachment
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemAttachment**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [EnumDataType(typeof(SystemAttachmentType))]
        public SystemAttachmentType Type { get; set; }

        [Display(Name = "SystemAttachment**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Name { get; set; }

        [Display(Name = "SystemAttachment**RealName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string FileName { get; set; }

        [Display(Name = "SystemAttachment**FileExtension")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string FileExtension { get; set; }

        [Display(Name = "SystemAttachment**Route")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string FileLocation { get; set; }

        [Display(Name = "SystemAttachment**FileSize")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string FileSize { get; set; }

        [Display(Name = "SystemAttachment**CreateDateTime")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public DateTime CreateDateTime { get; set; } = DateTime.Now;

        [Display(Name = "SystemAttachment**ModifiedDate")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public DateTime ModifiedDateTime { get; set; }

        [Display(Name = "SystemAttachment**VersionNumber")]
        public string VersionNumber { get; set; }

        [Display(Name = "SystemAttachment**IsCheckout")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsCheckout { get; set; } = false;

        [Display(Name = "SystemAttachment**UploadedByUserId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(450)]
        [ForeignKey(nameof(ApplicationUser))]
        public string UploadedByUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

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
