using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.SupportTicketing
{
    public class SupportTicketingTypeViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SupportTicketingTypeViewModel**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "SupportTicketingTypeViewModel**DefaultMessage")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string DefaultMessage { get; set; }

        [Display(Name = "SupportTicketingTypeViewModel**CloseTicketAfterHours")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int CloseTicketAfterHours { get; set; }

        [Display(Name = "SupportTicketingTypeViewModel**ValidFrom")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public DateTime ValidFrom { get; set; } = DateTime.Now;

        [Display(Name = "SupportTicketingTypeViewModel**ValidTo")]
        public DateTime? ValidTo { get; set; }
        public string RowId { get; set; }
    }
}
