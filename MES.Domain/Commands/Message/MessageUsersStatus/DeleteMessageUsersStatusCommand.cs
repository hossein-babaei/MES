namespace MES.Domain.Commands.Message.MessageUsersStatus
{
    public class DeleteMessageUsersStatusCommand : MessageUsersStatusCommand
    {
        public DeleteMessageUsersStatusCommand()
        {

        }

        public DeleteMessageUsersStatusCommand(long id)
        {
            Id = id;
        }
    }
}
