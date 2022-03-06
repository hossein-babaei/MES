using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.Message;
using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageRoom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Message;
using MES.Domain.Models.Message;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.Message
{
    public class MessageRoomService : Service<MessageRoom, MessageRoomViewModel, CreateMessageRoomCommand, EditMessageRoomCommand, DeleteMessageRoomCommand>, IMessageRoomService
    {
        private readonly IMapper _autoMapper;
        private readonly IMessageRoomRepository _repository;

        public MessageRoomService(IMessageRoomRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateMessageRoomCommand(), new EditMessageRoomCommand(), new DeleteMessageRoomCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<List<MessageDropdownContentViewModel>> MessageDropdownContent(string userId)
        {
            return await _repository.GetMessageDropdownContent(userId).AsNoTracking().ProjectTo<MessageDropdownContentViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.UpdatedAt).ToListAsync();
        }
    }
}
