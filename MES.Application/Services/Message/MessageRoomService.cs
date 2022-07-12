using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.Message;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageRoom;
using MES.Domain.Commands.Message.MessageRoom.Custom;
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
        private readonly IMediatorHandler _bus;
        private readonly IMessageRoomRepository _repository;

        public MessageRoomService( IMessageRoomRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateMessageRoomCommand(), new EditMessageRoomCommand(), new DeleteMessageRoomCommand())
        {
            _autoMapper = autoMapper;
            _bus = bus;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> CreateRoomWithDependency(CreateRoomWithDependencyViewModel input)
        {
            return await _bus.SendCommand(new CreateRoomWithDependencyCommand
            {
                CommaSepratedSlectedUsers = input.CommaSepratedSlectedUsers,
                GroupAvatar = input.GroupAvatar,
                Title = input.Title,
                UserId = input.UserId
            });
        }

        public async Task<List<ChatSidebarViewModel>> GetChatSidebar(string userId)
        {
            var thisUserRooms = await _repository.GetMessageSidebar(userId, "User").AsNoTracking().ProjectTo<ChatSidebarViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
            var thisUserGroups = await _repository.GetMessageSidebar(userId, "Group").AsNoTracking().ProjectTo<ChatSidebarViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();

            thisUserRooms.AddRange(thisUserGroups);
            return thisUserRooms.OrderByDescending(a => a.UpdatedAt).ToList();
        }

        public async Task<long?> GetRoomGroupIdByRoomRowId(string rowId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.RowId.Equals(rowId)).Select(a => a.GroupId).FirstOrDefaultAsync();
        }

        public async Task<long?> GetRoomIdByRoomRowId(string rowId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.RowId.Equals(rowId)).Select(a => a.Id).FirstOrDefaultAsync();
        }

        public async Task<bool> IsUserInHistory(string currentUserId, string otherUserId)
        {
            return await _repository.IsUserInHistory(currentUserId, otherUserId);
        }

        public async Task<List<MessageDropdownContentViewModel>> MessageDropdownContent(string userId)
        {
            return await _repository.GetMessageDropdownContent(userId).AsNoTracking().ProjectTo<MessageDropdownContentViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.UpdatedAt).ToListAsync();
        }
    }
}
