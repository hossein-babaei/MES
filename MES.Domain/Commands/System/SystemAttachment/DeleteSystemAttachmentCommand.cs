using MES.Application.Library.Enums;
using System;

namespace MES.Domain.Commands.System.SystemAttachment
{
    public class DeleteSystemAttachmentCommand : SystemAttachmentCommand
    {
        public DeleteSystemAttachmentCommand()
        {

        }

        public DeleteSystemAttachmentCommand(long id, SystemAttachmentType type, string name, string route, string fileSize, DateTime createDateTime, string uploadedByUserId)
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
