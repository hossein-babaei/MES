using System;

namespace MES.Application.SearchModels.Message
{
    public class MessageUsersStatusSearchModel
    {
        public long Id { get; set; }
        public bool IsOnline { get; set; }
        public DateTime LastSeen { get; set; }
        public string ConnectionId { get; set; }
        public string UserId { get; set; }
        public ApplicationUserSearchModel ApplicationUser { get; set; }
    }
}
