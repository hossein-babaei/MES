using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.SearchModels.System
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemMailReceivers
    {
        [Key]
        public long Id { get; set; }

        public EmailReceiverType Type { get; set; }

        public long SystemMailId { get; set; }
        public SystemMail SystemMail { get; set; }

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
