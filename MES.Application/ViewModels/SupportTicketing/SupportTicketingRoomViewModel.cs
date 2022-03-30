using MES.Application.Library.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.SupportTicketing
{
    public class SupportTicketingRoomViewModel
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string TicketCode { get; set; }
        public string Subject { get; set; }
        public SupportTicketingStatus Status { get; set; }
        public string StartedByUserId { get; set; }
        public string EndedByUserId { get; set; }
        public long SupporterId { get; set; }
        public long SupportTicketingTypeId { get; set; }
        public long SubModuleId { get; set; }
        public long FunctionId { get; set; }
        public string RowId { get; set; }
    }

    public class SupportTicketingDetailViewModel
    {
        public long Id { get; set; }

        public string RowId { get; set; }

        [Display(Name = "SupportTicketingDetailViewModel**TicketCode")]
        [StringLength(16)]
        public string TicketCode { get; set; }

        [Display(Name = "SupportTicketingDetailViewModel**Subject")]
        public string Subject { get; set; }

        [Display(Name = "SupportTicketingDetailViewModel**Status")]
        public SupportTicketingStatus Status { get; set; }

        public string StartedByUserId { get; set; }

        public long SupporterId { get; set; }

        public long SupportTicketingTypeId { get; set; }

        [Display(Name = "SupportTicketingDetailViewModel**SupportTicketingTypeTitle")]
        public string SupportTicketingTypeTitle { get; set; }

        [Display(Name = "SupportTicketingDetailViewModel**FunctionName")]
        public string FunctionName { get; set; }

        [Display(Name = "SupportTicketingDetailViewModel**CreatedAt")]
        public DateTime CreatedAt { get; set; }

        [Display(Name = "SupportTicketingDetailViewModel**UpdatedAt")]
        public DateTime UpdatedAt { get; set; }

        public List<SupportTicketingDetailMessageViewModel> Messages { get; set; }
    }

    public class SupportTicketingDetailMessageViewModel
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Content { get; set; }
        public string Attachment { get; set; }
        public string AttachmentName { get; set; }
        public long SupportTicketingRoomId { get; set; }
        public string SenderId { get; set; }
        public string SenderName { get; set; }
        public string RowId { get; set; }
    }

    public class TicketListDialogViewModel
    {
        public string RowId { get; set; }
        public string Subject { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class NewTicketViewModel
    {
        [Display(Name = "NewTicketViewModel**Subject")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Subject { get; set; }

        [Display(Name = "NewTicketViewModel**SupportTicketingTypeId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long SupportTicketingTypeId { get; set; }

        [Display(Name = "NewTicketViewModel**SubModuleId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long SubModuleId { get; set; }

        [Display(Name = "NewTicketViewModel**FunctionId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long FunctionId { get; set; }

        [Display(Name = "NewTicketViewModel**Content")]
        public string Content { get; set; }

        [Display(Name = "NewTicketViewModel**Attachment")]
        public IFormFile Attachment { get; set; }
    }

    public class TicketDialogViewModel
    {
        public string Subject { get; set; }
        public string TicketTypeTitle { get; set; }
        public string RoomRowId { get; set; }
        public int TotalCount { get; set; }
        public string StartedByUserId { get; set; }
        public string RoomSupporterUserId { get; set; }
        public List<SupportTicketingMessageViewModel> Messages { get; set; }
    }

    public class OpenTicketsViewModel
    {
        public long SupporterId { get; set; }
        public int Count { get; set; }
    }

    public class SupportTicketingListViewModel
    {
        public long Id { get; set; }
        public string RowId { get; set; }

        [Display(Name = "SupportTicketingListViewModel**TicketCode")]
        [StringLength(16)]
        public string TicketCode { get; set; }

        [Display(Name = "SupportTicketingListViewModel**Subject")]
        public string Subject { get; set; }

        [Display(Name = "SupportTicketingListViewModel**Status")]
        public SupportTicketingStatus Status { get; set; }

        [Display(Name = "SupportTicketingListViewModel**StarterName")]
        public string StarterName { get; set; }

        public long SupportTicketingTypeId { get; set; }

        [Display(Name = "SupportTicketingListViewModel**SupportTicketingTypeTitle")]
        public string SupportTicketingTypeTitle { get; set; }

        [Display(Name = "SupportTicketingListViewModel**SubModuleName")]
        public string SubModuleName { get; set; }

        [Display(Name = "SupportTicketingListViewModel**FunctionName")]
        public string FunctionName { get; set; }

        [Display(Name = "SupportTicketingListViewModel**UpdatedAt")]
        public DateTime UpdatedAt { get; set; }
    }

    public class UserSupportTicketingListViewModel
    {
        public long Id { get; set; }
        public string RowId { get; set; }

        [Display(Name = "UserSupportTicketingListViewModel**TicketCode")]
        [StringLength(16)]
        public string TicketCode { get; set; }

        [Display(Name = "UserSupportTicketingListViewModel**Subject")]
        public string Subject { get; set; }

        [Display(Name = "UserSupportTicketingListViewModel**Status")]
        public SupportTicketingStatus Status { get; set; }

        [Display(Name = "UserSupportTicketingListViewModel**SupporterNickName")]
        public string SupporterNickName { get; set; }

        public long SupportTicketingTypeId { get; set; }

        [Display(Name = "UserSupportTicketingListViewModel**SupportTicketingTypeTitle")]
        public string SupportTicketingTypeTitle { get; set; }

        [Display(Name = "UserSupportTicketingListViewModel**SubModuleName")]
        public string SubModuleName { get; set; }

        [Display(Name = "UserSupportTicketingListViewModel**FunctionName")]
        public string FunctionName { get; set; }

        [Display(Name = "UserSupportTicketingListViewModel**UpdatedAt")]
        public DateTime UpdatedAt { get; set; }
    }
}
