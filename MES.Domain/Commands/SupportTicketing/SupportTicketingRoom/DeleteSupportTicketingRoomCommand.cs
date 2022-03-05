namespace MES.Domain.Commands.SupportTicketing.SupportTicketingRoom
{
    public class DeleteSupportTicketingRoomCommand : SupportTicketingRoomCommand
    {
        public DeleteSupportTicketingRoomCommand()
        {

        }

        public DeleteSupportTicketingRoomCommand(long id)
        {
            Id = id;
        }
    }
}
