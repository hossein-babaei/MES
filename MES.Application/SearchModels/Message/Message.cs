using System;
using System.Collections.Generic;

namespace MES.Application.SearchModels.Message
{
    public class MessageSearchModel
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string MessageContent { get; set; }
        public string MessageFile { get; set; }
        public long MessageRoomId { get; set; }
        public MessageRoomSearchModel MessageRoom { get; set; }
        public long? ReplyMessageId { get; set; }
        public MessageSearchModel ReplyMessage { get; set; }
        public string SenderId { get; set; }
        public ApplicationUserSearchModel ApplicationUser { get; set; }

        public ICollection<MessageRecipientSearchModel> MessageRecipients_MessageId { get; set; }
    }
}
