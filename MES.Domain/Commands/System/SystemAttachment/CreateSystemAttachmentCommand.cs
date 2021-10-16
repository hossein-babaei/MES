using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemAttachment
{
    public class CreateSystemAttachmentCommand : SystemAttachmentCommand
    {
        public CreateSystemAttachmentCommand()
        {

        }

        public CreateSystemAttachmentCommand(SystemAttachmentType type, string name, string route, string fileSize, string uploadedByUserId)
        {
            Id = 0;
            Type = type;
            Name = name;
            Route = route;
            FileSize = fileSize;
            UploadedByUserId = uploadedByUserId;
        }
    }
}
