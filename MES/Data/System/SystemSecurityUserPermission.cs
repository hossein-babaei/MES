using MES.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Data
{
    [Index(nameof(RowId))]
    public class SystemSecurityUserPermission
    {
        [Key]
        public long Id { get; set; }

        [StringLength(450)]
        [Required]
        public string UserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public long? ModuleId { get; set; }
        public SystemModule SystemModule { get; set; }

        public long? SubModuleId { get; set; }
        public SystemSubModule SystemSubModule { get; set; }

        public long? FunctionId { get; set; }
        public SystemFunction SystemFunction { get; set; }

        public long? ParentId { get; set; }

        public byte PermissionType { get; set; } = (byte)SystemPermissionTypes.Deny;

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
