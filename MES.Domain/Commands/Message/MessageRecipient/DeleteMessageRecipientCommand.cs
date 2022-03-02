namespace MES.Domain.Commands.Message.MessageRecipient
{
    public class DeleteMessageRecipientCommand : MessageRecipientCommand
    {
        public DeleteMessageRecipientCommand()
        {

        }

        public DeleteMessageRecipientCommand(long id)
        {
            Id = id;
        }
    }
}
