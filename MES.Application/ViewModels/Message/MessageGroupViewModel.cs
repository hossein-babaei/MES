using MES.Application.Library.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace MES.Application.ViewModels.Message
{
    public class MessageGroupViewModel
    {
        public long Id { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string Title { get; set; }
        public MessageGroupTypes Type { get; set; }
        public string Avatar { get; set; }
        public string OwnerUserId { get; set; }
        public long MessageRoomId { get; set; }
        public string RowId { get; set; }
    }

    public class GetEditMessageGroupViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Avatar { get; set; }
        public string RowId { get; set; }
        public string OwnerUserId { get; set; }
        public List<MessageRoomUserWithUserInfo> RoomUsers { get; set; }
    }

    public class EditMessageGroupCustomViewModel
    {
        public string RowId { get; set; }
        public string Title { get; set; }
        public IFormFile Avatar { get; set; }
        public string UploadPath { get; set; }
    }
}
