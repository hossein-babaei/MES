using System;

namespace MES.Domain.DirectCommands.Message.MessageRoom
{
    public class GetMessageSidebarCommand
    {
        public string RoomRowId { get; set; }
        public string SidebarItemName { get; set; }
        public string SidebarItemId { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsOnline { get; set; }
        public int UnreadMessageCount { get; set; }
        public string Avatar { get; set; }
        public bool IsGroup { get; set; }
        public string Type { get; set; }
        public string RoomRecipient { get; set; }
    }
}
