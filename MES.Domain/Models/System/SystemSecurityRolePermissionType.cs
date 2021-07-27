using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models
{
    [Index(nameof(RowId))]
    public class SystemSecurityRolePermissionType
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public byte Type { get; set; }

        [Required]
        [ForeignKey(nameof(SystemSecurityRolePermission))]
        public long RolePermissionId { get; set; }
        public SystemSecurityRolePermission SystemSecurityRolePermission { get; set; }

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
