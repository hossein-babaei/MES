using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingSupporterAccess
{
    public class SupportTicketingSupporterAccessCommand : Command
    {
        public long Id { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public long SupporterId { get; set; }
        public long SubModuleId { get; set; }
        public long FunctionId { get; set; }
    }
}
