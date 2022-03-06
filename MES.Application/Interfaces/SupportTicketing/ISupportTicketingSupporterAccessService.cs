using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporterAccess;
using MES.Domain.Models;

namespace MES.Application.Interfaces.SupportTicketing
{
    public interface ISupportTicketingSupporterAccessService : IService<SupportTicketingSupporterAccess, SupportTicketingSupporterAccessViewModel, CreateSupportTicketingSupporterAccessCommand, EditSupportTicketingSupporterAccessCommand, DeleteSupportTicketingSupporterAccessCommand>
    {
    }
}
