using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.System
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemCompanyMailSetting
    {
        [Key]
        public long Id { get; set; }

        [EnumDataType(typeof(SystemCompanyMailType))]
        public SystemCompanyMailType MailType { get; set; }

        [StringLength(256)]
        [Display(Name = "SystemCompanyMailSetting**SmtpDomain")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string SmtpDomain { get; set; }

        [Display(Name = "SystemCompanyMailSetting**SmtpPort")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int SmtpPort { get; set; }

        [StringLength(256)]
        [Display(Name = "SystemCompanyMailSetting**MailAddress")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string MailAddress { get; set; }

        [StringLength(128)]
        [Display(Name = "SystemCompanyMailSetting**Username")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Username { get; set; }

        [StringLength(128)]
        [Display(Name = "SystemCompanyMailSetting**Password")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Password { get; set; }

        [StringLength(128)]
        [Display(Name = "SystemCompanyMailSetting**DisplayName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string DisplayName { get; set; }

        [Display(Name = "SystemCompanyMailSetting**Ssl")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool Ssl { get; set; }

        [Required(ErrorMessage = "Filling {0} is required.")]
        [ForeignKey(nameof(SystemCompany))]
        public long SystemCompanyId { get; set; }
        public SystemCompany SystemCompany { get; set; }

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
