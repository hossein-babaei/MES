using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemTranslate
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemTranslate**Key")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Key { get; set; }

        [Display(Name = "SystemTranslate**Value")]
        public string Value { get; set; }

        [Display(Name = "SystemTranslate**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [EnumDataType(typeof(SystemTranslateTypes))]
        public SystemTranslateTypes Type { get; set; } = SystemTranslateTypes.ViewsAndContents;

        [EnumDataType(typeof(SystemTranslateSystemTypes))]
        [IgnoreProperty]
        public SystemTranslateSystemTypes? SystemType { get; set; }

        public DateTime CreateDateTime { get; set; } = DateTime.Now;
        public DateTime LastModifiedDateTime { get; set; } = DateTime.Now;

        [Display(Name = "SystemTranslate**Language")]
        [ForeignKey(nameof(SystemLanguage))]
        public long? LanguageId { get; set; }
        [JsonIgnore]
        public SystemLanguage SystemLanguage { get; set; }

        [JsonIgnore]
        public ICollection<SystemHelp> SystemHelps_SystemTranslateId { get; set; }

        [JsonIgnore]
        public ICollection<SystemRoute> SystemRoutes_SystemTranslateId { get; set; }

        [Required]
        [StringLength(36)]
        [IgnoreProperty]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Timestamp]
        [IgnoreProperty]
        public byte[] RowVersion { get; set; } = new byte[] { (byte)DateTime.Now.Ticks };
    }
}
