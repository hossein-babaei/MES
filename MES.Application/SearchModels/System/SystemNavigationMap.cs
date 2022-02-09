using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemNavigationMap
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "NavigationMap**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "NavigationMap**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [EnumDataType(typeof(NavigationMapTypes))]
        public NavigationMapTypes Type { get; set; } = NavigationMapTypes.Function;

        [Display(Name = "NavigationMap**Url")]
        public string Url { get; set; }

        [Display(Name = "NavigationMap**Sequence")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int Sequence { get; set; } = 1;

        [Display(Name = "NavigationMap**Icon")]
        public string Icon { get; set; }

        public long ParentId { get; set; } = 0;

        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsChild { get; set; }

        public HierarchyId TreeId { get; set; } //re-factor

        [ForeignKey(nameof(NavigationMapType))]
        public long TypeId { get; set; }
        public SystemNavigationMapType NavigationMapType { get; set; }

        [Display(Name = "NavigationMap**SystemFunction")]
        [ForeignKey(nameof(SystemFunction))]
        public long? FunctionId { get; set; }
        public SystemFunction SystemFunction { get; set; }

        [ForeignKey(nameof(SystemSecurityRoute))]
        public long? RouteId { get; set; }
        public SystemRoute SystemSecurityRoute { get; set; }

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
