namespace MES.Domain.Commands.Message.Message
{
    public class DeleteMessageCommand : MessageCommand
    {
        public DeleteMessageCommand()
        {

        }

        public DeleteMessageCommand(long id)
        {
            Id = id;
        }
    }
}
