using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Domain.Models.Workflow;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemRoute
    {
        [Key]
        public long Id { get; set; }

        [StringLength(128)]
        [Display(Name = "SystemRoute**ControllerName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ControllerName { get; set; }

        [StringLength(128)]
        [Display(Name = "SystemRoute**ActionName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ActionName { get; set; }

        [Display(Name = "SystemRoute**QueryString")]
        public string QueryString { get; set; }

        [StringLength(128)]
        [Display(Name = "SystemRoute**DisplayName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string DisplayName { get; set; }

        [Display(Name = "SystemRoute**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [EnumDataType(typeof(SystemRouteTypes))]
        public SystemRouteTypes Type { get; set; } = SystemRouteTypes.Other;

        [ForeignKey(nameof(SystemFunction))]
        public long? FunctionId { get; set; }
        public SystemFunction SystemFunction { get; set; }

        [ForeignKey(nameof(SystemTranslate))]
        public long? SystemTranslateId { get; set; }
        public SystemTranslate SystemTranslate { get; set; }

        public string ModelName { get; set; }

        public ICollection<WorkflowStep> WorkflowSteps_RouteId { get; set; }
        public ICollection<SystemNavigationMap> SystemNavigationMaps_RouteId { get; set; }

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
