using MES.Domain.Base.Interfaces;
using MES.Domain.DirectCommands.Message.MessageRoom;
using MES.Domain.Models.Message;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Domain.Interfaces.Message
{
    public interface IMessageRoomRepository : IRepository<MessageRoom>
    {
        public Task<bool> IsUserInHistory(string currentUserId, string otherUserId);
        public IQueryable<GetMessageSidebarCommand> GetMessageSidebar(string userId, string type);
        public IQueryable<GetMessageDropdownContentCommand> GetMessageDropdownContent(string userId);
    }
}
