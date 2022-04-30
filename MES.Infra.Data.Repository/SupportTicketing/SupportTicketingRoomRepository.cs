using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.DirectCommands.SupportTicketing.SupportTicketingRoom;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Models;
using MES.Infra.Data.Base;
using System.Collections.Generic;
using System.Linq;

namespace MES.Infra.Data.Repository.SupportTicketing
{
    public class SupportTicketingRoomRepository : Repository<SupportTicketingRoom>, ISupportTicketingRoomRepository
    {
        public SupportTicketingRoomRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        public IQueryable<GetTicketDetailCommand> GetTicketDetail(string rowId)
        {
            var db = _dbFactory.DbContext;

            return from a in db.SupportTicketingRoom
                   join b in db.SystemFunction on a.FunctionId equals b.Id
                   join c in db.SupportTicketingType on a.SupportTicketingTypeId equals c.Id
                   where a.RowId.Equals(rowId)
                   select new GetTicketDetailCommand
                   {
                       CreatedAt = a.CreatedAt,
                       UpdatedAt = a.UpdatedAt,
                       FunctionName = b.Name,
                       Id = a.Id,
                       RowId = a.RowId,
                       Status = a.Status,
                       Subject = a.Subject,
                       TicketCode = a.TicketCode,
                       SupporterId = a.SupporterId,
                       SupportTicketingTypeId = a.SupportTicketingTypeId,
                       SupportTicketingTypeTitle = c.Title,
                       StartedByUserId = a.StartedByUserId
                   };
        }

        private List<PresentationNotifierModel> Validation(CommandType commandType, SupportTicketingRoom SupportTicketingRoom)
        {
           return new List<PresentationNotifierModel>();
        }
    }
}
