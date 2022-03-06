using AutoMapper;
using MES.Application.Interfaces.SupportTicketing;
using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Models;

namespace MES.Application.Services.SupportTicketing
{
    public class SupportTicketingSupporterService : Service<SupportTicketingSupporter, SupportTicketingSupporterViewModel, CreateSupportTicketingSupporterCommand, EditSupportTicketingSupporterCommand, DeleteSupportTicketingSupporterCommand>, ISupportTicketingSupporterService
    {
        public SupportTicketingSupporterService(ISupportTicketingSupporterRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSupportTicketingSupporterCommand(), new EditSupportTicketingSupporterCommand(), new DeleteSupportTicketingSupporterCommand())
        {
        }
    }
}
