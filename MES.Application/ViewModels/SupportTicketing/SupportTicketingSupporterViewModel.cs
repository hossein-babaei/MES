using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.SupportTicketing
{
    public class SupportTicketingSupporterViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SupportTicketingSupporterViewModel**NickName")]
        public string NickName { get; set; }

        [Display(Name = "SupportTicketingSupporterViewModel**ValidFrom")]
        public DateTime ValidFrom { get; set; }

        [Display(Name = "SupportTicketingSupporterViewModel**ValidTo")]
        public DateTime? ValidTo { get; set; }

        [Display(Name = "SupportTicketingSupporterViewModel**UserId")]
        public string UserId { get; set; }
        public string RowId { get; set; }
    }

    public class CreateSupporterViewModel
    {
        [Display(Name = "Select User")]
        public string UserId { get; set; }

        [Display(Name = "CreateSupporterViewModel**NickName")]
        [StringLength(256, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string NickName { get; set; }

        [Required]
        public string FunctionIds { get; set; }
    }

    public class EditSupporterViewModel
    {
        [Required]
        public string RowId { get; set; }

        [Display(Name = "Select User")]
        public string UserId { get; set; }

        public string FullName { get; set; }

        [Display(Name = "EditSupporterViewModel**NickName")]
        [StringLength(256, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string NickName { get; set; }

        [Required]
        public string FunctionIds { get; set; }
    }

    public class SupporterListViewModel
    {
        public long Id { get; set; }
        public string RowId { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string NickName { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
    }
}
