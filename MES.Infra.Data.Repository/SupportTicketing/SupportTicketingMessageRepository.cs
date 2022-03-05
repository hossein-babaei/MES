using MES.Application.Library.Enums;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Models;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.SupportTicketing
{
    public class SupportTicketingMessageRepository : Repository<SupportTicketingMessage>, ISupportTicketingMessageRepository
    {
        public SupportTicketingMessageRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, SupportTicketingMessage SupportTicketingMessage)
        {
            return true;
        }
    }
}
