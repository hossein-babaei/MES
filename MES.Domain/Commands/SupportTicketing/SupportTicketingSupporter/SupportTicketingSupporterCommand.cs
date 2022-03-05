using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter
{
    public class SupportTicketingSupporterCommand : Command
    {
        public long Id { get; set; }
        public string NickName { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string UserId { get; set; }
    }
}
