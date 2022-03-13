using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Message.MessageRoom.Custom
{
    public class CreateRoomWithDependencyCommand : Command
    {
        public string UserId { get; set; }
        public string Title { get; set; }
        public string CommaSepratedSlectedUsers { get; set; }
        public string GroupAvatar { get; set; }
        public MessageGroupTypes GroupType { get; set; }
    }
}
