using MES.Application.Library.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Mvc.Models
{
    public class TicketListDialogVM
    {
        public string RowId { get; set; }
        public string Subject { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class NewTicketVM
    {
        [Display(Name = "NewTicketVM**Subject")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Subject { get; set; }

        [Display(Name = "NewTicketVM**SupportTicketingTypeId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long SupportTicketingTypeId { get; set; }

        [Display(Name = "NewTicketVM**SubModuleId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long SubModuleId { get; set; }

        [Display(Name = "NewTicketVM**FunctionId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long FunctionId { get; set; }

        [Display(Name = "NewTicketVM**Content")]
        public string Content { get; set; }

        [Display(Name = "NewTicketVM**Attachment")]
        public IFormFile Attachment { get; set; }
    }

    public class MyTicketListVM
    {
        public string RowId { get; set; }

        [Display(Name = "MyTicketListVM**TicketCode")]
        [StringLength(16)]
        public string TicketCode { get; set; }

        [Display(Name = "MyTicketListVM**Subject")]
        public string Subject { get; set; }

        [Display(Name = "MyTicketListVM**Status")]
        public SupportTicketingStatus Status { get; set; }

        [Display(Name = "MyTicketListVM**SupporterNickName")]
        public string SupporterNickName { get; set; }

        public long SupportTicketingTypeId { get; set; }

        [Display(Name = "MyTicketListVM**SupportTicketingTypeTitle")]
        public string SupportTicketingTypeTitle { get; set; }

        [Display(Name = "MyTicketListVM**SubModuleName")]
        public string SubModuleName { get; set; }

        [Display(Name = "MyTicketListVM**FunctionName")]
        public string FunctionName { get; set; }

        [Display(Name = "MyTicketListVM**UpdatedAt")]
        public DateTime UpdatedAt { get; set; }
    }

    public class SupportTicketingListVM
    {
        public string RowId { get; set; }

        [Display(Name = "SupportTicketingListVM**TicketCode")]
        [StringLength(16)]
        public string TicketCode { get; set; }

        [Display(Name = "SupportTicketingListVM**Subject")]
        public string Subject { get; set; }

        [Display(Name = "SupportTicketingListVM**Status")]
        public SupportTicketingStatus Status { get; set; }

        [Display(Name = "SupportTicketingListVM**StarterName")]
        public string StarterName { get; set; }

        public long SupportTicketingTypeId { get; set; }

        [Display(Name = "SupportTicketingListVM**SupportTicketingTypeTitle")]
        public string SupportTicketingTypeTitle { get; set; }

        [Display(Name = "SupportTicketingListVM**SubModuleName")]
        public string SubModuleName { get; set; }

        [Display(Name = "SupportTicketingListVM**FunctionName")]
        public string FunctionName { get; set; }

        [Display(Name = "SupportTicketingListVM**UpdatedAt")]
        public DateTime UpdatedAt { get; set; }
    }

    public class SupportTicketingDetailVM
    {
        public long Id { get; set; }

        public string RowId { get; set; }

        [Display(Name = "SupportTicketingDetailVM**TicketCode")]
        [StringLength(16)]
        public string TicketCode { get; set; }

        [Display(Name = "SupportTicketingDetailVM**Subject")]
        public string Subject { get; set; }

        [Display(Name = "SupportTicketingDetailVM**Status")]
        public SupportTicketingStatus Status { get; set; }

        public string StartedByUserId { get; set; }

        public long SupporterId { get; set; }

        public long SupportTicketingTypeId { get; set; }

        [Display(Name = "SupportTicketingDetailVM**SupportTicketingTypeTitle")]
        public string SupportTicketingTypeTitle { get; set; }

        [Display(Name = "SupportTicketingDetailVM**FunctionName")]
        public string FunctionName { get; set; }

        [Display(Name = "SupportTicketingDetailVM**CreatedAt")]
        public DateTime CreatedAt { get; set; }

        [Display(Name = "SupportTicketingDetailVM**UpdatedAt")]
        public DateTime UpdatedAt { get; set; }

        public List<SupportTicketingDetailMessageVM> Messages { get; set; }
    }

    public class SupportTicketingDetailMessageVM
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

    public class SupporterListVM
    {
        public string RowId { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string NickName { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
    }

    public class CreateSupporterVM
    {
        [Display(Name = "Select User")]
        public string UserId { get; set; }

        [Display(Name = "SupportTicketingSupporter**NickName")]
        [StringLength(256, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string NickName { get; set; }

        [Required]
        public string FunctionIds { get; set; }
    }

    public class EditSupporterVM
    {
        [Required]
        public string RowId { get; set; }

        [Display(Name = "Select User")]
        public string UserId { get; set; }

        public string FullName { get; set; }

        [Display(Name = "SupportTicketingSupporter**NickName")]
        [StringLength(256, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string NickName { get; set; }

        [Required]
        public string FunctionIds { get; set; }
    }

    public class CreateSupporterFunctionTreeVM
    {
        public long Id { get; set; }
        public long Row { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public string TranslatedTitle { get; set; }
        public long ParentId { get; set; }
    }

    public class EditSupporterFunctionTreeVM
    {
        public long Id { get; set; }
        public long Row { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public string TranslatedTitle { get; set; }
        public long ParentId { get; set; }
        public bool IsSelected { get; set; }
    }
}
