using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter.Custom
{
    public class DropSupporterCommand : Command
    {
        public string RowId { get; set; }
    }
}
