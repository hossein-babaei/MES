using System;
using System.Collections.Generic;

namespace MES.Application.SearchModels.Message
{
    public class MessageRoomSearchModel
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public string StartedByUserId { get; set; }
        public long? GroupId { get; set; }
        public MessageGroupSearchModel MessageGroup { get; set; }
        public ICollection<MessageSearchModel> Messages_MessageRoomId { get; set; }
        public ICollection<MessageRoomUserSearchModel> MessageRoomUsers_MessageRoomId { get; set; }
    }
}
