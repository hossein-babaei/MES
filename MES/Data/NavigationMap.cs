using MES.Data.System;
using MES.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Data
{
    [Index(nameof(RowId))]
    public class NavigationMap
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "NavigationMap**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "NavigationMap**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte Type { get; set; } = (byte)NavigationMapTypes.Function;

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

        public HierarchyId TreeId { get; set; }

        [ForeignKey(nameof(NavigationMapType))]
        public long TypeId { get; set; }
        public NavigationMapType NavigationMapType { get; set; }

        [ForeignKey(nameof(SystemFunction))]
        public long? FunctionId { get; set; }
        public SystemFunction SystemFunction { get; set; }

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }

        public NavigationMap ToEntity()
        {
            return new NavigationMap
            {
                FunctionId = FunctionId,
                Icon = Icon,
                Title = Title,
                Sequence = Sequence,
                ParentId = ParentId,
                Id = Id,
                Type = Type,
                IsChild = IsChild,
                NavigationMapType = NavigationMapType,
                RowId = RowId,
                RowVersion = RowVersion,
                SystemFunction = SystemFunction,
                TreeId = TreeId,
                TypeId = TypeId,
                Url = Url
            };
        }
    }
}
