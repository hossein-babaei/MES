using MES.Application.Library.Enums;
using MES.Domain.Interfaces.Message;
using MES.Infra.Data.Base;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MES.Application.Library.PresentationNotifier;

namespace MES.Infra.Data.Repository.Message
{
    public class MessageRepository : Repository<Domain.Models.Message.Message>, IMessageRepository
    {
        public MessageRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        public async Task<List<long>> GetUnreadMessagesIdList(string userId, string messageRoomRowId)
        {
            var db = _dbFactory.DbContext;

            return await (from a in db.MessageRecipient
                          join b in db.Message on a.MessageId equals b.Id
                          join c in db.MessageRoom on b.MessageRoomId equals c.Id
                          where !a.IsRead && a.UserId.Equals(userId) && c.RowId.Equals(messageRoomRowId)
                          select b.Id).OrderBy(a => a).ToListAsync();
        }

        private List<PresentationNotifierModel> Validation(CommandType commandType, Domain.Models.Message.Message Message)
        {
           return new List<PresentationNotifierModel>();
        }
    }
}
