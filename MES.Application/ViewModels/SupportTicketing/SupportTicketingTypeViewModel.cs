using System;

namespace MES.Application.ViewModels.SupportTicketing
{
    public class SupportTicketingTypeViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string DefaultMessage { get; set; }
        public int CloseTicketAfterHours { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string RowId { get; set; }
    }
}
