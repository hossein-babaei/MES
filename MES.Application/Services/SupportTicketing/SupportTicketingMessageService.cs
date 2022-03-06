using AutoMapper;
using MES.Application.Interfaces.SupportTicketing;
using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingMessage;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Models;

namespace MES.Application.Services.SupportTicketing
{
    public class SupportTicketingMessageService : Service<SupportTicketingMessage, SupportTicketingMessageViewModel, CreateSupportTicketingMessageCommand, EditSupportTicketingMessageCommand, DeleteSupportTicketingMessageCommand>, ISupportTicketingMessageService
    {
        public SupportTicketingMessageService(ISupportTicketingMessageRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSupportTicketingMessageCommand(), new EditSupportTicketingMessageCommand(), new DeleteSupportTicketingMessageCommand())
        {
        }
    }
}
