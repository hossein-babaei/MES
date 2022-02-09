using MES.Application.Library.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.System
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemCompanySmsSetting
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemCompanySmsSetting**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ProviderName { get; set; }

        [StringLength(128)]
        [Display(Name = "SystemCompanySmsSetting**Username")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Username { get; set; }

        [StringLength(128)]
        [Display(Name = "SystemCompanySmsSetting**Password")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Password { get; set; }

        [Display(Name = "SystemCompanySmsSetting**IsDefault")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsDefault { get; set; }

        [Display(Name = "SystemCompanySmsSetting**IsActive")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsActive { get; set; }

        [Required(ErrorMessage = "Filling {0} is required.")]
        [ForeignKey(nameof(SystemCompany))]
        public long SystemCompanyId { get; set; }
        public SystemCompany SystemCompany { get; set; }

        public ICollection<SystemCompanySmsTemplate> SystemCompanySmsTemplates_SystemCompanySmsSettingId { get; set; }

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
