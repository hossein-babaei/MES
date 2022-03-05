namespace MES.Domain.Commands.SupportTicketing.SupportTicketingSupporterAccess
{
    public class DeleteSupportTicketingSupporterAccessCommand : SupportTicketingSupporterAccessCommand
    {
        public DeleteSupportTicketingSupporterAccessCommand()
        {

        }

        public DeleteSupportTicketingSupporterAccessCommand(long id)
        {
            Id = id;
        }
    }
}
