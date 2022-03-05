using System;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingMessage
{
    public class EditSupportTicketingMessageCommand: SupportTicketingMessageCommand
    {
        public EditSupportTicketingMessageCommand()
        {

        }

        public EditSupportTicketingMessageCommand(long id, DateTime createdAt, string content, string attachment, string attachmentName, long supportTicketingRoomId, string senderId)
        {
            Id = id;
            CreatedAt = createdAt;
            Content = content;
            Attachment = attachment;
            AttachmentName = attachmentName;
            SupportTicketingRoomId = supportTicketingRoomId;
            SenderId = senderId;
        }
    }
}
