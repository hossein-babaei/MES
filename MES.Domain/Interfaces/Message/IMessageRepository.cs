using MES.Domain.Base.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Domain.Interfaces.Message
{
    public interface IMessageRepository : IRepository<Models.Message.Message>
    {
        public Task<List<long>> GetUnreadMessagesIdList(string userId, string messageRoomRowId);
    }
}
