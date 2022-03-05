using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingType
{
    public class SupportTicketingTypeCommand : Command
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string DefaultMessage { get; set; }
        public int CloseTicketAfterHours { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
    }
}
