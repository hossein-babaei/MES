using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.System
{
    [Index(nameof(RowId))]
    public class SystemConfig
    {
        [Key]
        public long Id { get; set; }

        [StringLength(256)]
        [Display(Name = "SystemConfig**MailSmtpDomain")]
        public string MailSmtpDomain { get; set; }

        [Display(Name = "SystemConfig**MailSmtpPort")]
        public int MailSmtpPort { get; set; }

        [StringLength(256)]
        [Display(Name = "SystemConfig**MailAddress")]
        public string MailAddress { get; set; }

        [StringLength(128)]
        [Display(Name = "SystemConfig**MailUsername")]
        public string MailUsername { get; set; }

        [StringLength(128)]
        [Display(Name = "SystemConfig**MailPassword")]
        public string MailPassword { get; set; }

        [StringLength(128)]
        [Display(Name = "SystemConfig**MailDisplayName")]
        public string MailDisplayName { get; set; }

        [Display(Name = "SystemConfig**MailSsl")]
        public bool MailSsl { get; set; }

        [Display(Name = "SystemConfig**Language")]
        [ForeignKey(nameof(SystemLanguage))]
        public long? LanguageId { get; set; }
        public SystemLanguage SystemLanguage { get; set; }

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
