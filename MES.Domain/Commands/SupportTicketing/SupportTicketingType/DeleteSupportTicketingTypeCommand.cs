namespace MES.Domain.Commands.SupportTicketing.SupportTicketingType
{
    public class DeleteSupportTicketingTypeCommand : SupportTicketingTypeCommand
    {
        public DeleteSupportTicketingTypeCommand()
        {

        }

        public DeleteSupportTicketingTypeCommand(long id)
        {
            Id = id;
        }
    }
}
