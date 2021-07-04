using MES.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Data
{
    [Index(nameof(RowId))]
    public class SystemSecurityRoute
    {
        [Key]
        public long Id { get; set; }

        [StringLength(128)]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ControllerName { get; set; }

        [StringLength(128)]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ActionName { get; set; }

        public string QueryString { get; set; }

        [StringLength(128)]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string DisplayName { get; set; }

        public byte Type { get; set; } = (byte)SystemRouteTypes.Other;

        public long FunctionId { get; set; }
        public SystemFunction SystemFunction { get; set; }

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
