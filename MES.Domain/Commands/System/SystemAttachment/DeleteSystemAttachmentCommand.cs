using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemAttachment
{
    public class DeleteSystemAttachmentCommand : Command
    {
        public long Id { get; set; }

        public DeleteSystemAttachmentCommand()
        {

        }

        public DeleteSystemAttachmentCommand(long id)
        {
            Id = id;
        }
    }
}
