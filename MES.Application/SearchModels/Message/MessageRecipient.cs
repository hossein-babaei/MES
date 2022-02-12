using System;

namespace MES.Application.SearchModels.Message
{
    public class MessageRecipientSearchModel
    {
        public long Id { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadDateTime { get; set; }
        public long MessageId { get; set; }
        public MessageSearchModel Message { get; set; }
        public string UserId { get; set; }
        public ApplicationUserSearchModel ApplicationUser { get; set; }
    }
}
