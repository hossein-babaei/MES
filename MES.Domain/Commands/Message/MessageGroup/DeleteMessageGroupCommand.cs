namespace MES.Domain.Commands.Message.MessageGroup
{
    public class DeleteMessageGroupCommand : MessageGroupCommand
    {
        public DeleteMessageGroupCommand()
        {

        }

        public DeleteMessageGroupCommand(long id)
        {
            Id = id;
        }
    }
}
