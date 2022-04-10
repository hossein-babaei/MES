using MES.Application.Library.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.Message
{
    public class MessageGroupViewModel
    {
        public long Id { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }

        [Display(Name = "MessageGroupViewModel**Title")]
        public string Title { get; set; }
        public MessageGroupTypes Type { get; set; }

        [Display(Name = "MessageGroupViewModel**Avatar")]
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
        public string[] SelectedUserIds { get; set; }
    }

    public class MessageGroupManagementViewModel
    {
        public long Id { get; set; }
        public string RowId { get; set; }

        [Display(Name = "MessageGroupManagementViewModel**Title")]
        public string Title { get; set; }

        [Display(Name = "MessageGroupManagementViewModel**Avatar")]
        public string Avatar { get; set; }

        [Display(Name = "MessageGroupManagementViewModel**OwnerName")]
        public string OwnerName { get; set; }

        [Display(Name = "MessageGroupManagementViewModel**ValidFrom")]
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
    }
}
