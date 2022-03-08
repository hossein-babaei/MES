using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageRoom;
using MES.Domain.Models.Message;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.Message
{
    public interface IMessageRoomService : IService<MessageRoom, MessageRoomViewModel, CreateMessageRoomCommand, EditMessageRoomCommand, DeleteMessageRoomCommand>
    {
        /// <summary>
        /// Chat Sidebar Data
        /// </summary>
        /// <param name="userId">Id of current user</param>
        /// <param name="type">User or Group</param>
        public Task<List<ChatSidebarViewModel>> GetChatSidebar(string userId);
        public Task<List<MessageDropdownContentViewModel>> MessageDropdownContent(string userId);
        public Task<bool> IsUserInHistory(string currentUserId, string otherUserId);
        public Task<long?> GetRoomGroupIdByRoomRowId(string rowId);
        public Task<long?> GetRoomIdByRoomRowId(string rowId);
        public Task<List<PresentationNotifierModel>> CreateRoomWithDependency(CreateRoomWithDependencyViewModel input);
    }
}
