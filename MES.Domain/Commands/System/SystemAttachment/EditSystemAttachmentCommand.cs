using MES.Application.Library.Enums;
using System;

namespace MES.Domain.Commands.System.SystemAttachment
{
    public class EditSystemAttachmentCommand : SystemAttachmentCommand
    {
        public EditSystemAttachmentCommand()
        {

        }

        public EditSystemAttachmentCommand(long id, SystemAttachmentType type, string name, string route, string fileSize, DateTime createDateTime, string uploadedByUserId)
        {
            Id = id;
            Type = type;
            Name = name;
            Route = route;
            FileSize = fileSize;
            CreateDateTime = createDateTime;
            UploadedByUserId = uploadedByUserId;
        }
    }
}
