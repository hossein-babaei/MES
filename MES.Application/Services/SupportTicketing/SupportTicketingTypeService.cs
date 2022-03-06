using AutoMapper;
using MES.Application.Interfaces.SupportTicketing;
using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingType;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Models;

namespace MES.Application.Services.SupportTicketing
{
    public class SupportTicketingTypeService : Service<SupportTicketingType, SupportTicketingTypeViewModel, CreateSupportTicketingTypeCommand, EditSupportTicketingTypeCommand, DeleteSupportTicketingTypeCommand>, ISupportTicketingTypeService
    {
        public SupportTicketingTypeService(ISupportTicketingTypeRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSupportTicketingTypeCommand(), new EditSupportTicketingTypeCommand(), new DeleteSupportTicketingTypeCommand())
        {
        }
    }
}
