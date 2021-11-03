using MES.Application.Library.Enums;
using System;

namespace MES.Domain.Commands.System.SystemAttachment
{
    public class CreateSystemAttachmentCommand : SystemAttachmentCommand
    {
        public string RowId { get; set; }

        public CreateSystemAttachmentCommand()
        {

        }

        public CreateSystemAttachmentCommand(SystemAttachmentType type, string name, string fileName, string fileExtension, string fileLocation, string fileSize, string uploadedByUserId, string rowId)
        {
            Id = 0;
            Type = type;
            Name = name;
            FileName = fileName;
            FileExtension = fileExtension;
            FileLocation = fileLocation;
            FileSize = fileSize;
            CreateDateTime = DateTime.Now;
            UploadedByUserId = uploadedByUserId;
            RowId = rowId;
        }
    }
}
