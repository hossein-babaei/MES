namespace MES.Domain.Commands.SupportTicketing.SupportTicketingMessage
{
    public class DeleteSupportTicketingMessageCommand: SupportTicketingMessageCommand
    {
        public DeleteSupportTicketingMessageCommand()
        {

        }

        public DeleteSupportTicketingMessageCommand(long id)
        {
            Id = id;
        }
    }
}
