using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingType.Custom
{
    public class DropTypeCommand : Command
    {
        public string RowId { get; set; }
    }
}
