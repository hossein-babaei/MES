using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models
{
    [Index(nameof(RowId))]
    public class SystemSecurityUserPermissionType
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [EnumDataType(typeof(SystemPermissionTypes))]
        public SystemPermissionTypes Type { get; set; }

        [Required]
        [ForeignKey(nameof(SystemSecurityUserPermission))]
        public long UserPermissionId { get; set; }
        public SystemSecurityUserPermission SystemSecurityUserPermission { get; set; }

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
