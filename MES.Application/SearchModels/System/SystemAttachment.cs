using MES.Application.Library.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.System
{
    public class SystemAttachment
    {
        public long Id { get; set; }

        [EnumDataType(typeof(SystemAttachmentType))]
        public SystemAttachmentType Type { get; set; }
        public string Name { get; set; }
        public string FileName { get; set; }
        public string FileExtension { get; set; }
        public string FileLocation { get; set; }
        public string FileSize { get; set; }
        public DateTime CreateDateTime { get; set; } = DateTime.Now;
        public DateTime ModifiedDateTime { get; set; }
        public string VersionNumber { get; set; }
        public bool IsCheckout { get; set; } = false;

        [ForeignKey(nameof(ApplicationUser))]
        public string UploadedByUserId { get; set; }
        public ApplicationUserSearchModel ApplicationUser { get; set; }
    }
}
