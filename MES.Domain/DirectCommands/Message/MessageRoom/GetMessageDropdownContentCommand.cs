using System;

namespace MES.Domain.DirectCommands.Message.MessageRoom
{
    public class GetMessageDropdownContentCommand
    {
        public long RoomId { get; set; }
        public string ChatPartnerName { get; set; }
        public string ChatPartnerId { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsOnline { get; set; }
        public string MessageRowId { get; set; }
        public string MessageContent { get; set; }
        public string MessageFile { get; set; }
        public int UnreadMessageCount { get; set; }
    }
}
