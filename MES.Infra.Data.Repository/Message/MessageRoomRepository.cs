using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.DirectCommands.Message.MessageRoom;
using MES.Domain.Interfaces.Message;
using MES.Domain.Models.Message;
using MES.Infra.Data.Base;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Infra.Data.Repository.Message
{
    public class MessageRoomRepository : Repository<MessageRoom>, IMessageRoomRepository
    {
        public MessageRoomRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        public IQueryable<GetMessageDropdownContentCommand> GetMessageDropdownContent(string userId)
        {
            var db = _dbFactory.DbContext;

            var query = from a in db.MessageRoom
                        join b in db.MessageRoomUser on a.Id equals b.MessageRoomId
                        where !b.UserId.Equals(userId) && (from m in db.MessageRoomUser
                                                           where m.UserId == userId && m.MessageRoomId == a.Id
                                                           select m).Any()
                        join c in db.ApplicationUser on b.UserId equals c.Id
                        join d in db.MessageUsersStatuses on b.UserId equals d.UserId into dd
                        from e in dd.DefaultIfEmpty()
                        let f = (from message in db.Message
                                 join messageRecipient in db.MessageRecipient on message.Id equals messageRecipient.MessageId
                                 where message.MessageRoomId.Equals(a.Id) && !messageRecipient.IsRead && messageRecipient.UserId.Equals(userId)
                                 select message).OrderByDescending(a => a.CreatedAt).FirstOrDefault()
                        where f != null

                        select new GetMessageDropdownContentCommand
                        {
                            IsOnline = e == null ? false : e.IsOnline,
                            RoomId = a.Id,
                            ChatPartnerName = c.Firstname + " " + c.Lastname,
                            ChatPartnerId = c.Id,
                            UpdatedAt = a.UpdatedAt,
                            UnreadMessageCount = ((from h in db.Message
                                                   join i in db.MessageRecipient on new { messageId = h.Id, roomId = h.MessageRoomId } equals new { messageId = i.MessageId, roomId = a.Id }
                                                   where i.UserId == userId && i.IsRead == false
                                                   select i.Id).Count()),
                            MessageContent = f.MessageContent,
                            MessageFile = f.MessageFile,
                            MessageRowId = f.RowId
                        };
            return query;
        }

        public IQueryable<GetMessageSidebarCommand> GetMessageSidebar(string userId, string type)
        {
            var db = _dbFactory.DbContext;

            if (type == "User")
            {
                return from b in db.MessageRoom
                       join c in db.MessageRoomUser on b.Id equals c.MessageRoomId
                       where !c.UserId.Equals(userId) && (from m in db.MessageRoomUser
                                                          where m.UserId == userId && m.MessageRoomId == b.Id
                                                          select m).Any() && !b.GroupId.HasValue
                       join d in db.ApplicationUser on c.UserId equals d.Id
                       join e in db.MessageUsersStatuses on c.UserId equals e.UserId into ee
                       from f in ee.DefaultIfEmpty()
                       select new GetMessageSidebarCommand
                       {
                           IsOnline = f == null ? false : f.IsOnline,
                           IsGroup = b.GroupId.HasValue,
                           RoomRowId = b.RowId,
                           SidebarItemName = d.Firstname + " " + d.Lastname,
                           SidebarItemId = d.Id,
                           Avatar = d.Avatar,
                           Type = "User",
                           UpdatedAt = b.UpdatedAt,
                           RoomRecipient = JsonConvert.SerializeObject(from r in db.MessageRoomUser where r.MessageRoomId.Equals(b.Id) && !r.UserId.Equals(userId) select r.UserId).ToString(),
                           UnreadMessageCount = ((from h in db.Message
                                                  join i in db.MessageRecipient on new { messageId = h.Id, roomId = h.MessageRoomId } equals new { messageId = i.MessageId, roomId = b.Id }
                                                  where i.UserId == userId && i.IsRead == false
                                                  select i.Id).Count())
                       };
            }
            else
            {
                return from b in db.MessageRoom
                       join c in db.MessageRoomUser on b.Id equals c.MessageRoomId
                       where c.UserId.Equals(userId) && b.GroupId.HasValue
                       join g in db.MessageGroup on b.GroupId equals g.Id
                       select new GetMessageSidebarCommand
                       {
                           IsOnline = true,
                           IsGroup = b.GroupId.HasValue,
                           RoomRowId = b.RowId,
                           SidebarItemName = g.Title,
                           SidebarItemId = g.RowId,
                           Avatar = g.Avatar,
                           Type = "Group",
                           UpdatedAt = b.UpdatedAt,
                           RoomRecipient = JsonConvert.SerializeObject(from r in db.MessageRoomUser where r.MessageRoomId.Equals(b.Id) && !r.UserId.Equals(userId) select r.UserId).ToString(),
                           UnreadMessageCount = ((from h in db.Message
                                                  join i in db.MessageRecipient on new { messageId = h.Id, roomId = h.MessageRoomId } equals new { messageId = i.MessageId, roomId = b.Id }
                                                  where i.UserId == userId && i.IsRead == false
                                                  select i.Id).Count())
                       };
            }
        }

        public async Task<bool> IsUserInHistory(string currentUserId, string otherUserId)
        {
            var db = _dbFactory.DbContext;

            return await (from a in db.MessageRoomUser
                          where a.UserId.Equals(currentUserId)
                          join b in db.MessageRoom on a.MessageRoomId equals b.Id
                          where !b.GroupId.HasValue
                          join c in db.MessageRoomUser on b.Id equals c.MessageRoomId
                          where c.UserId.Equals(otherUserId)
                          select c).AnyAsync();
        }

        private List<PresentationNotifierModel> Validation(CommandType commandType, MessageRoom MessageRoom)
        {
          return new List<PresentationNotifierModel>();
        }
    }
}
