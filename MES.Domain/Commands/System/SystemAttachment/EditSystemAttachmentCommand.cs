using MES.Application.Library.Enums;
using System;

namespace MES.Domain.Commands.System.SystemAttachment
{
    public class EditSystemAttachmentCommand : SystemAttachmentCommand
    {
        public EditSystemAttachmentCommand()
        {

        }

        public EditSystemAttachmentCommand(long id, SystemAttachmentType type, string name, string fileName, string fileExtension, string fileLocation, string fileSize, string versionNumber, bool isCheckout, string uploadedByUserId)
        {
            Id = id;
            Type = type;
            Name = name;
            FileName = fileName;
            FileExtension = fileExtension;
            FileLocation = fileLocation;
            FileSize = fileSize;
            VersionNumber = versionNumber;
            IsCheckout = isCheckout;
            UploadedByUserId = uploadedByUserId;
        }
    }
}
