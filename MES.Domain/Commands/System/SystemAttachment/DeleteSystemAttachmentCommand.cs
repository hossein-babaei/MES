using MES.Application.Library.Enums;
using System;

namespace MES.Domain.Commands.System.SystemAttachment
{
    public class DeleteSystemAttachmentCommand : SystemAttachmentCommand
    {
        public DeleteSystemAttachmentCommand()
        {

        }

        public DeleteSystemAttachmentCommand(long id, SystemAttachmentType type, string name, string fileName, string fileExtension, string fileLocation, string fileSize, DateTime createDateTime, string versionNumber, bool isCheckout, string uploadedByUserId)
        {
            Id = id;
            Type = type;
            Name = name;
            FileName = fileName;
            FileExtension = fileExtension;
            FileLocation = fileLocation;
            FileSize = fileSize;
            CreateDateTime = createDateTime;
            VersionNumber = versionNumber;
            IsCheckout = isCheckout;
            UploadedByUserId = uploadedByUserId;
        }
    }
}
