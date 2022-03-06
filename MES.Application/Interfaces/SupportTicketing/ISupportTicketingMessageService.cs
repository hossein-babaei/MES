using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingMessage;
using MES.Domain.Models;

namespace MES.Application.Interfaces.SupportTicketing
{
    public interface ISupportTicketingMessageService : IService<SupportTicketingMessage, SupportTicketingMessageViewModel, CreateSupportTicketingMessageCommand, EditSupportTicketingMessageCommand, DeleteSupportTicketingMessageCommand>
    {
    }
}
