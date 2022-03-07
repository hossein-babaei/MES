using MES.Application.Library.Models;
using MES.Domain.Core.Commands;
using System.Collections.Generic;

namespace MES.Domain.Commands.Message.Message.Custom
{
    public class SaveChatMessageCustomCommand : SaveChatMessageCommand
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
