using MES.Application.Library.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.SearchModels
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemNavigationMapType
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "NavigationMapType**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        public ICollection<SystemNavigationMap> Navigations_TypeId { get; set; }

        [Display(Name = "NavigationMapType**IsSystemic")]
        public bool IsSystemic { get; set; } = false;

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
