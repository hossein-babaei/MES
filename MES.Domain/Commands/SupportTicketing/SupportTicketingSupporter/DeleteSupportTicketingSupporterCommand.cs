namespace MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter
{
    public class DeleteSupportTicketingSupporterCommand : SupportTicketingSupporterCommand
    {
        public DeleteSupportTicketingSupporterCommand()
        {

        }

        public DeleteSupportTicketingSupporterCommand(long id)
        {
            Id = id;
        }
    }
}
