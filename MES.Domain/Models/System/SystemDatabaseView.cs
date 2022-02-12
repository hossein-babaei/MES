using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Domain.Models.System
{
    public class SystemDatabaseView
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemDatabaseViews**ViewName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string ViewName { get; set; }

        [Display(Name = "SystemDatabaseViews**ViewCommand")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ViewCommand { get; set; }

        [Display(Name = "SystemDatabaseViews**ViewType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [EnumDataType(typeof(SystemDatabaseViewType))]
        public SystemDatabaseViewType ViewType { get; set; }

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
