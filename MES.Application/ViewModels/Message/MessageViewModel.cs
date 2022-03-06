using System;

namespace MES.Application.ViewModels.Message
{
    public class MessageViewModel
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string MessageContent { get; set; }
        public string MessageFile { get; set; }
        public long MessageRoomId { get; set; }
        public long? ReplyMessageId { get; set; }
        public string SenderId { get; set; }
        public string RowId { get; set; }
    }
}
