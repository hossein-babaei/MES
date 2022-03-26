using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter.Custom
{
    public class CreateSupportTicketingSupporterCustomCommand : Command
    {
        public string UserId { get; set; }
        public string NickName { get; set; }
        public string FunctionIds { get; set; }
    }
}
