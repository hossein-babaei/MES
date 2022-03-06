using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageRoomUser;
using MES.Domain.Models.Message;

namespace MES.Application.Interfaces.Message
{
    public interface IMessageRoomUserService : IService<MessageRoomUser, MessageRoomUserViewModel, CreateMessageRoomUserCommand, EditMessageRoomUserCommand, DeleteMessageRoomUserCommand>
    {
    }
}
