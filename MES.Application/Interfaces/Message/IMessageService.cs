using MES.Application.Library.Models;
using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.Message;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.Message
{
    public interface IMessageService : IService<Domain.Models.Message.Message, MessageViewModel, CreateMessageCommand, EditMessageCommand, DeleteMessageCommand>
    {
        public Task<long?> GetMessageIdByRowId(string rowId);
        public Task<List<long>> GetUnreadMessagesIdList(string userId, string messageRoomRowId);
        public Task<int> RemainingMessageCount(long roomId, long lastMessageId);
        public Task<int> RemainingMessageCountWithoutValCheck(long roomId, long lastMessageId);
        public Task<SaveChatMessageOutputModel> SaveChatMessage(SaveMessageViewModel input);
        public Task<List<ChatConversationsViewModel>> GetChatConversation(long roomId, List<long> unreadIdList);
        public Task<List<ChatConversationsViewModel>> GetChatConversation(long roomId, long lastMessageId);
        public Task<List<ChatConversationsViewModel>> GetChatConversation(long roomId, long lastMessageId, long messageId);
    }
}
