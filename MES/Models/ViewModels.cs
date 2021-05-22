using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Models
{
    public class RoomStatusVM
    {
        public string UserId { get; set; }
        public long RoomId { get; set; }
    }

    public class SystemHelpListVM
    {
        public long Id { get; set; }
        public string TranslateKey { get; set; }
        public string RegionShortName { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string AdminName { get; set; }
        public long SystemTranslateId { get; set; }
    }
    public class HeaderMessageDropdownVM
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

    public class ChatSidebarVM
    {
        public string RoomRowId { get; set; }
        public string ChatPartnerName { get; set; }
        public string ChatPartnerId { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsOnline { get; set; }
        public int UnreadMessageCount { get; set; }
        public string Avatar { get; set; }
    }

    public class ChatOnlineUsersVM
    {
        public string Id { get; set; }
        public string ConnectionId { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public bool IsOnline { get; set; }
    }

    public class ChangeLanguageDropDownVM
    {
        public string Name { get; set; }
        public string NativeName { get; set; }
        public string RegionName { get; set; }
    }

    public class GroupAnnotationTranslateVM
    {
        public long Id { get; set; }
        public string Key { get; set; }
        public string Model { get; set; }
        public string Value { get; set; }
        public string Language { get; set; }
    }
}
