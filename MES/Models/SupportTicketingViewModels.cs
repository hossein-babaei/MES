using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Models
{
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
