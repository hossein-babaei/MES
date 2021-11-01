using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemAttachment
{
    public class CreateSystemAttachmentCommand : SystemAttachmentCommand
    {
        public string RowId { get; set; }

        public CreateSystemAttachmentCommand()
        {

        }

        public CreateSystemAttachmentCommand(SystemAttachmentType type, string name, string route, string fileSize, string uploadedByUserId, string rowId)
        {
            Id = 0;
            Type = type;
            Name = name;
            Route = route;
            FileSize = fileSize;
            UploadedByUserId = uploadedByUserId;
            RowId = rowId;
        }
    }
}
