using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models
{
    [Index(nameof(RowId))]
    public class SystemSecurityRoute
    {
        [Key]
        public long Id { get; set; }

        [StringLength(128)]
        [Display(Name = "SystemSecurityRoute**ControllerName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ControllerName { get; set; }

        [StringLength(128)]
        [Display(Name = "SystemSecurityRoute**ActionName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ActionName { get; set; }

        [Display(Name = "SystemSecurityRoute**QueryString")]
        public string QueryString { get; set; }

        [StringLength(128)]
        [Display(Name = "SystemSecurityRoute**DisplayName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string DisplayName { get; set; }

        [Display(Name = "SystemSecurityRoute**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [EnumDataType(typeof(SystemRouteTypes))]
        public SystemRouteTypes Type { get; set; } = SystemRouteTypes.Other;

        [ForeignKey(nameof(SystemFunction))]
        public long? FunctionId { get; set; }
        public SystemFunction SystemFunction { get; set; }

        public ICollection<SystemNavigationMap> SystemNavigationMaps_RouteId { get; set; }

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
