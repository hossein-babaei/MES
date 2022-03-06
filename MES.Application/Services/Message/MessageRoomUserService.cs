using AutoMapper;
using MES.Application.Interfaces.Message;
using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageRoomUser;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Message;
using MES.Domain.Models.Message;

namespace MES.Application.Services.Message
{
    public class MessageRoomUserService : Service<MessageRoomUser, MessageRoomUserViewModel, CreateMessageRoomUserCommand, EditMessageRoomUserCommand, DeleteMessageRoomUserCommand>, IMessageRoomUserService
    {
        public MessageRoomUserService(IMessageRoomUserRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateMessageRoomUserCommand(), new EditMessageRoomUserCommand(), new DeleteMessageRoomUserCommand())
        {
        }
    }
}
