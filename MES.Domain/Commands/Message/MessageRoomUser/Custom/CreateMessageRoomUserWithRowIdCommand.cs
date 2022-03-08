using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Message.MessageRoomUser.Custom
{
    public class CreateMessageRoomUserWithRowIdCommand : Command
    {
        public string RowId { get; set; }
        public string UserId { get; set; }
        public long MessageGroupId { get; set; }
    }
}
