using MES.Application.Library.Enums;
using System;

namespace MES.Application.ViewModels.System
{
    public class SystemAttachmentViewModel
    {
        public long Id { get; set; }
        public SystemAttachmentType Type { get; set; }
        public string Name { get; set; }
        public string Route { get; set; }
        public string FileSize { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string UploadedByUserId { get; set; }
        public string RowId { get; set; }
    }
}
