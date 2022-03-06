using System;

namespace MES.Application.ViewModels.Message
{
    public class MessageUsersStatusViewModel
    {
        public long Id { get; set; }
        public bool IsOnline { get; set; }
        public DateTime LastSeen { get; set; }
        public string ConnectionId { get; set; }
        public string UserId { get; set; }
        public string RowId { get; set; }
    }
}
