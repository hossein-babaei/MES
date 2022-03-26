using MES.Application.Library.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Mvc.Models
{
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

    public class SupporterListVM
    {
        public string RowId { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string NickName { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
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
