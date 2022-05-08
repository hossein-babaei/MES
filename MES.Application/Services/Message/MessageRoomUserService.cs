using AutoMapper;
using MES.Application.Interfaces.Message;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageRoomUser;
using MES.Domain.Commands.Message.MessageRoomUser.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Message;
using MES.Domain.Models.Message;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Services.Message
{
    public class MessageRoomUserService : Service<MessageRoomUser, MessageRoomUserViewModel, CreateMessageRoomUserCommand, EditMessageRoomUserCommand, DeleteMessageRoomUserCommand>, IMessageRoomUserService
    {
        private readonly IMediatorHandler _bus;
        private readonly IMapper _autoMapper;

        public MessageRoomUserService(IMessageRoomUserRepository repository, IMediatorHandler bus, IMapper autoMapper, IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache) : base(memoryCache, httpContextAccessor, repository, bus, autoMapper, new CreateMessageRoomUserCommand(), new EditMessageRoomUserCommand(), new DeleteMessageRoomUserCommand())
        {
            _bus = bus;
            _autoMapper = autoMapper;
        }

        public async Task<List<PresentationNotifierModel>> CreateMessageRoomUserWithRowId(CreateMessageGroupRequestViewModel request)
        {
            return await _bus.SendCommand(new CreateMessageRoomUserWithRowIdCommand
            {
                MessageGroupId = request.MessageGroupId,
                RowId = request.RowId,
                UserId = request.UserId
            });
        }

        public async Task<List<PresentationNotifierModel>> UpdateMessageRoomUserByValidTo(string rowId)
        {
            return await _bus.SendCommand(new UpdateMessageRoomUserByValidToCommand { RowId = rowId });
        }
    }
}
