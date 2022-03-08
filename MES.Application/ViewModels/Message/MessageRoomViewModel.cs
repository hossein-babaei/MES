using MES.Application.Library.Enums;
using System;

namespace MES.Application.ViewModels.Message
{
    public class MessageRoomViewModel
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string StartedByUserId { get; set; }
        public long? GroupId { get; set; }
        public string RowId { get; set; }
    }

    public class MessageDropdownContentViewModel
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

    public class ChatSidebarViewModel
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

    public class CreateRoomWithDependencyViewModel
    {
        public string UserId { get; set; }
        public string Title { get; set; }
        public string CommaSepratedSlectedUsers { get; set; }
        public string GroupAvatar { get; set; }
        public MessageGroupTypes GroupType { get; set; }
    }
}
