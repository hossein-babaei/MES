using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Message.MessageRoomUser.Custom
{
    public class UpdateMessageRoomUserByValidToCommand : Command
    {
        public string RowId { get; set; }
    }
}
