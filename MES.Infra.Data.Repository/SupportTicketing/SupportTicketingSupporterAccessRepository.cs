using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Models;
using MES.Infra.Data.Base;
using System.Collections.Generic;

namespace MES.Infra.Data.Repository.SupportTicketing
{
    public class SupportTicketingSupporterAccessRepository : Repository<SupportTicketingSupporterAccess>, ISupportTicketingSupporterAccessRepository
    {
        public SupportTicketingSupporterAccessRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private List<PresentationNotifierModel> Validation(CommandType commandType, SupportTicketingSupporterAccess SupportTicketingSupporterAccess)
        {
           return new List<PresentationNotifierModel>();
        }
    }
}
