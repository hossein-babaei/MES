using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.System.SystemAttachment
{
    public class SystemAttachmentCommand : Command
    {
        public long Id { get; set; }
        public SystemAttachmentType Type { get; set; }
        public string Name { get; set; }
        public string FileName { get; set; }
        public string FileExtension { get; set; }
        public string FileLocation { get; set; }
        public string FileSize { get; set; }
        public DateTime CreateDateTime { get; set; } = DateTime.Now;
        public DateTime ModifiedDateTime { get; set; }
        public string VersionNumber { get; set; }
        public bool IsCheckout { get; set; }
        public string UploadedByUserId { get; set; }
    }
}
