using System;

namespace MES.Application.ViewModels.SupportTicketing
{
    public class SupportTicketingSupporterViewModel
    {
        public long Id { get; set; }
        public string NickName { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string UserId { get; set; }
        public string RowId { get; set; }
    }
}
