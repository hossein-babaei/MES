using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Domain.Models.System
{
    [Index(nameof(RowId))]
    public class SystemMailReceivers
    {
        [Key]
        public long Id { get; set; }

        public EmailReceiverType Type { get; set; }

        public long SystemMailId { get; set; }
        public SystemMail SystemMail { get; set; }

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
