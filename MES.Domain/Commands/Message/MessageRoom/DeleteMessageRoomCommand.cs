namespace MES.Domain.Commands.Message.MessageRoom
{
    public class DeleteMessageRoomCommand : MessageRoomCommand
    {
        public DeleteMessageRoomCommand()
        {

        }

        public DeleteMessageRoomCommand(long id)
        {
            Id = id;
        }
    }
}
