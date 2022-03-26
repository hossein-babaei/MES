using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter.Custom
{
    public class EditSupportTicketingSupporterCustomCommand : Command
    {
        public string RowId { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string NickName { get; set; }
        public string FunctionIds { get; set; }
    }
}
