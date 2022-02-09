using System;

namespace MES.Application.SearchModels.Message
{
    public class MessageRoomUserSearchModel
    {
        public long Id { get; set; }
        public DateTime ValidFrom { get; set; } = DateTime.Now;
        public DateTime? ValidTo { get; set; }
        public long MessageRoomId { get; set; }
        public MessageRoomSearchModel MessageRoom { get; set; }
        public string UserId { get; set; }
        public ApplicationUserSearchModel ApplicationUser { get; set; }
    }
}
