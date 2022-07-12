using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.Message;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.Models;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.Message;
using MES.Domain.Commands.Message.Message.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Message;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.Message
{
    public class MessageService : Service<Domain.Models.Message.Message, MessageViewModel, CreateMessageCommand, EditMessageCommand, DeleteMessageCommand>, IMessageService
    {
        private readonly IMapper _autoMapper;
        private readonly IMediatorHandler _bus;
        private readonly IMessageRepository _repository;

        public MessageService( IMessageRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateMessageCommand(), new EditMessageCommand(), new DeleteMessageCommand())
        {
            _autoMapper = autoMapper;
            _bus = bus;
            _repository = repository;
        }

        public async Task<List<ChatConversationsViewModel>> GetChatConversation(long roomId, List<long> unreadIdList)
        {
            var query = _repository.Get().Include(a => a.ApplicationUser).Include(a => a.MessageRecipients_MessageId).Include(a => a.ReplyMessage).AsNoTracking().Where(a => a.MessageRoomId.Equals(roomId));

            var data = await query.Where(a => a.Id >= unreadIdList.First()).ProjectTo<ChatConversationsViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.CreatedAt).ToListAsync();
            data.AddRange(await query.Where(a => a.Id < unreadIdList.First()).ProjectTo<ChatConversationsViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.CreatedAt).Take(20).ToListAsync());
            return data.OrderByDescending(a => a.CreatedAt).ToList();
        }

        public async Task<List<ChatConversationsViewModel>> GetChatConversation(long roomId, long lastMessageId)
        {
            return await _repository.Get().Include(a => a.ApplicationUser).Include(a => a.MessageRecipients_MessageId).Include(a => a.ReplyMessage).AsNoTracking()
                .Where(a => a.MessageRoomId.Equals(roomId) && lastMessageId.Equals(0L) ? true : a.Id < lastMessageId)
                .ProjectTo<ChatConversationsViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.CreatedAt).Take(20).ToListAsync();
        }

        public async Task<List<ChatConversationsViewModel>> GetChatConversation(long roomId, long lastMessageId, long messageId)
        {
            return await _repository.Get().Include(a => a.ApplicationUser).Include(a => a.MessageRecipients_MessageId).Include(a => a.ReplyMessage).AsNoTracking()
                .Where(a => a.MessageRoomId.Equals(roomId) && a.Id < lastMessageId && a.Id >= messageId)
                .ProjectTo<ChatConversationsViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.CreatedAt).ToListAsync();
        }

        public async Task<long?> GetMessageIdByRowId(string rowId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.RowId.Equals(rowId)).Select(a => a.Id).FirstOrDefaultAsync();
        }

        public async Task<List<long>> GetUnreadMessagesIdList(string userId, string messageRoomRowId)
        {
            return await _repository.GetUnreadMessagesIdList(userId, messageRoomRowId);
        }

        public async Task<int> RemainingMessageCount(long roomId, long lastMessageId)
        {
            return await _repository.Get().AsNoTracking().CountAsync(a => a.MessageRoomId.Equals(roomId) && lastMessageId.Equals(0L) ? true : a.Id < lastMessageId);
        }

        public async Task<int> RemainingMessageCountWithoutValCheck(long roomId, long lastMessageId)
        {
            return await _repository.Get().AsNoTracking().CountAsync(a => a.MessageRoomId.Equals(roomId) && a.Id < lastMessageId);
        }

        public async Task<SaveChatMessageOutputModel> SaveChatMessage(SaveMessageViewModel input)
        {
            return await _bus.SendSaveChatChatMessageCommand(new SaveChatMessageCustomCommand
            {
                ItemId = input.ItemId,
                Message = input.Message,
                Receivers = input.Receivers,
                ReplyMessageId = input.ReplyMessageId,
                RoomId = input.RoomId,
                RoomStatus = input.RoomStatus,
                Type = input.Type,
                UserId = input.UserId,
                FileName = input.FileName
            });
        }
    }
}
