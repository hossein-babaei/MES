using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.System
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemCompanySmsTemplate
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemCompanySmsTemplate**SmsTemplate")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string SmsTemplate { get; set; }

        [Display(Name = "SystemCompanySmsTemplate**IsActive")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsActive { get; set; }

        [Display(Name = "SystemCompanySmsTemplate**TemplateType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [EnumDataType(typeof(SmsTemplateType))]
        public SmsTemplateType TemplateType { get; set; }

        [Required(ErrorMessage = "Filling {0} is required.")]
        [ForeignKey(nameof(SystemCompanySmsSetting))]
        public long SystemCompanySmsSettingId { get; set; }
        public SystemCompanySmsSetting SystemCompanySmsSetting { get; set; }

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
