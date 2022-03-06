using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingType;
using MES.Domain.Models;

namespace MES.Application.Interfaces.SupportTicketing
{
    public interface ISupportTicketingTypeService : IService<SupportTicketingType, SupportTicketingTypeViewModel, CreateSupportTicketingTypeCommand, EditSupportTicketingTypeCommand, DeleteSupportTicketingTypeCommand>
    {
    }
}
