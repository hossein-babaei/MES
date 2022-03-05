using MES.Application.Library.Enums;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Models;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.SupportTicketing
{
    public class SupportTicketingSupporterRepository : Repository<SupportTicketingSupporter>, ISupportTicketingSupporterRepository
    {
        public SupportTicketingSupporterRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, SupportTicketingSupporter SupportTicketingSupporter)
        {
            return true;
        }
    }
}
