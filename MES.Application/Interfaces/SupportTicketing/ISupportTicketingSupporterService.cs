using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter;
using MES.Domain.Models;

namespace MES.Application.Interfaces.SupportTicketing
{
    public interface ISupportTicketingSupporterService : IService<SupportTicketingSupporter, SupportTicketingSupporterViewModel, CreateSupportTicketingSupporterCommand, EditSupportTicketingSupporterCommand, DeleteSupportTicketingSupporterCommand>
    {
    }
}
