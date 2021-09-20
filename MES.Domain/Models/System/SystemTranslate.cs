using MES.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models
{
    [Index(nameof(RowId))]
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

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
