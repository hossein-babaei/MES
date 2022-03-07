using System;

namespace MES.Application.ViewModels.Message
{
    public class MessageRecipientViewModel
    {
        public long Id { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadDateTime { get; set; }
        public long MessageId { get; set; }
        public string UserId { get; set; }
        public string RowId { get; set; }
    }

    public class ChatConversationsMessageReceiversJsonViewModel
    {
        public bool IsRead { get; set; }
        public string UserId { get; set; }
        public DateTime? ReadDateTime { get; set; }
    }
}
