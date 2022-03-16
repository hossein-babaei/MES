using MES.Domain.Base.Interfaces;
using MES.Domain.DirectCommands.SupportTicketing.SupportTicketingRoom;
using MES.Domain.Models;
using System.Linq;

namespace MES.Domain.Interfaces.SupportTicketing
{
    public interface ISupportTicketingRoomRepository : IRepository<SupportTicketingRoom>
    {
        public IQueryable<GetTicketDetailCommand> GetTicketDetail(string rowId);
    }
}
