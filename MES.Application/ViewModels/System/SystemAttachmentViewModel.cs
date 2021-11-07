using MES.Application.Library.Enums;
using Microsoft.AspNetCore.Http;
using System;

namespace MES.Application.ViewModels.System
{
    public class SystemAttachmentViewModel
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
        public string RowId { get; set; }
    }

    public class CreateSystemAttachmentViewModel
    {
        public SystemAttachmentType Type { get; set; }
        public IFormFile File { get; set; }
        public string ModifiedDateTimeUnix { get; set; }
        public string NewName { get; set; }
        public string LocationPath { get; set; }
        public string WebRootPath { get; set; }
        public string UploadedByUserId { get; set; }
        public string RowId { get; set; }
    }
}
