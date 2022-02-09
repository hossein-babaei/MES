using MES.Application.Library.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemEnumValue
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemEnumValue**EnumValName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string EnumValName { get; set; }

        [Display(Name = "SystemEnumValue**EnumValValue")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int EnumValValue { get; set; }

        [Required]
        [ForeignKey(nameof(SystemEnum))]
        public long EnumId { get; set; }
        public SystemEnum SystemEnum { get; set; }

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
