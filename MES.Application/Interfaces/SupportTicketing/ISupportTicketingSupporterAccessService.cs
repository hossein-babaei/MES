using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporterAccess;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.SupportTicketing
{
    public interface ISupportTicketingSupporterAccessService : IService<SupportTicketingSupporterAccess, SupportTicketingSupporterAccessViewModel, CreateSupportTicketingSupporterAccessCommand, EditSupportTicketingSupporterAccessCommand, DeleteSupportTicketingSupporterAccessCommand>
    {
        public Task<List<SupportTicketingSupporterAccessViewModel>> GetByFunctionId(long functionId, long subModuleId);
    }
}
