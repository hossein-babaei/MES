using MES.Application.Library.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Mvc.Models
{
    public class InlineEditVM
    {
        public string RowId { get; set; }
        public string Column { get; set; }
        public string Value { get; set; }
        public string CacheId { get; set; }
    }

    public class EnumNameValuePairVM
    {
        public string Name { get; set; }
        public int Value { get; set; }
    }

    public class SearchDataRequest
    {
        public string[] Input { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string SortBy { get; set; }
        public string SortType { get; set; }
    }


    public class SystemSearchModel
    {
        public string ActionMethod { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public List<SystemSearchFormModel> FormItems { get; set; }
    }

    public class SystemSearchFormModel
    {
        public string FieldLabel { get; set; }
        public string DefaultValue { get; set; } //comma seperated for select
        public string InputId { get; set; }
        public string InputName { get; set; }
        public bool IsRequired { get; set; } = true;
        public bool? IsChecked { get; set; }
        public string AdditionalInputClass { get; set; }
        public string InputContainerClass { get; set; } = "form-group col-12";
        public StandardSearchFormInputType InputType { get; set; }
    }

    public class MessageReceiversJsonVM
    {
        public bool IsRead { get; set; }
        public string UserId { get; set; }
        public DateTime? ReadDateTime { get; set; }
    }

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

    public class CreateGroupChatVM
    {
        [Display(Name = "CreateGroupChatVM**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "CreateGroupChatVM**Avatar")]
        public IFormFile Avatar { get; set; }

        [Display(Name = "CreateGroupChatVM**Users")]
        public string SelectedUsers { get; set; }
    }

    public class EditGroupChatVM
    {
        public string RowId { get; set; }

        [Display(Name = "EditGroupChatVM**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "EditGroupChatVM**Avatar")]
        public IFormFile Avatar { get; set; }
    }

    public class GroupManagerVM
    {
        public string RowId { get; set; }
        public string Title { get; set; }
        public string Avatar { get; set; }
        public string OwnerName { get; set; }
        public DateTime ValidFrom { get; set; }
    }

    public class ChatSidebarVM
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
