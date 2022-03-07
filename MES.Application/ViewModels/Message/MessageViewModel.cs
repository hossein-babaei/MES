using MES.Application.Library.Models;
using System;
using System.Collections.Generic;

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

    public class MessageWithSenderViewModel
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string MessageContent { get; set; }
        public string MessageFile { get; set; }
        public long MessageRoomId { get; set; }
        public long? ReplyMessageId { get; set; }
        public string SenderId { get; set; }
        public string SenderFirstname { get; set; }
        public string SenderLastname { get; set; }
        public string RowId { get; set; }
    }

    public class ChatConversationsViewModel
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string MessageContent { get; set; }
        public string MessageFile { get; set; }
        public long MessageRoomId { get; set; }
        public string SenderId { get; set; }
        public string RowId { get; set; }
        public string SenderFirstname { get; set; }
        public string SenderLastname { get; set; }
        public bool IsRead { get; set; }
        public long? ReplyMessageId { get; set; }
        public MessageWithSenderViewModel ReplyMessage { get; set; }
        public List<ChatConversationsMessageReceiversJsonViewModel> Receivers { get; set; }
    }

    public class SaveMessageViewModel
    {
        public long ReplyMessageId { get; set; }
        public string RoomId { get; set; }
        public string Message { get; set; }
        public string ItemId { get; set; }
        public string Type { get; set; }
        public string UserId { get; set; }
        public string FileName { get; set; }
        public List<string> Receivers { get; set; }
        public List<ChatRoomStatusModel> RoomStatus { get; set; }
    }
}
