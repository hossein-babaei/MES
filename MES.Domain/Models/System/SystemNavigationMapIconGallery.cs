using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Domain.Models
{
    [Index(nameof(RowId))]
    public class SystemNavigationMapIconGallery
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "Icon")]
        [StringLength(64)]
        public string IconName { get; set; }

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
