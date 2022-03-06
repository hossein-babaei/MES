using MES.Domain.Base.Interfaces;
using MES.Domain.DirectCommands.Message.MessageRoom;
using MES.Domain.Models.Message;
using System.Linq;

namespace MES.Domain.Interfaces.Message
{
    public interface IMessageRoomRepository : IRepository<MessageRoom>
    {
        public IQueryable<GetMessageSidebarCommand> GetMessageSidebar(string userId, string type);
        public IQueryable<GetMessageDropdownContentCommand> GetMessageDropdownContent(string userId);
    }
}
