using System;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingMessage
{
    public class CreateSupportTicketingMessageCommand : SupportTicketingMessageCommand
    {
        public CreateSupportTicketingMessageCommand()
        {

        }

        public CreateSupportTicketingMessageCommand(DateTime createdAt, string content, string attachment, string attachmentName, long supportTicketingRoomId, string senderId)
        {
            CreatedAt = createdAt;
            Content = content;
            Attachment = attachment;
            AttachmentName = attachmentName;
            SupportTicketingRoomId = supportTicketingRoomId;
            SenderId = senderId;
        }
    }
}
