using AutoMapper;
using MES.Application.Interfaces.SupportTicketing;
using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporterAccess;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Models;

namespace MES.Application.Services.SupportTicketing
{
    public class SupportTicketingSupporterAccessService : Service<SupportTicketingSupporterAccess, SupportTicketingSupporterAccessViewModel, CreateSupportTicketingSupporterAccessCommand, EditSupportTicketingSupporterAccessCommand, DeleteSupportTicketingSupporterAccessCommand>, ISupportTicketingSupporterAccessService
    {
        public SupportTicketingSupporterAccessService(ISupportTicketingSupporterAccessRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSupportTicketingSupporterAccessCommand(), new EditSupportTicketingSupporterAccessCommand(), new DeleteSupportTicketingSupporterAccessCommand())
        {
        }
    }
}
