namespace MES.Domain.Commands.Message.MessageRoomUser
{
    public class DeleteMessageRoomUserCommand : MessageRoomUserCommand
    {
        public DeleteMessageRoomUserCommand()
        {

        }

        public DeleteMessageRoomUserCommand(long id)
        {
            Id = id;
        }
    }
}
