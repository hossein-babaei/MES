using AutoMapper;
using MES.Application.Interfaces.SupportTicketing;
using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingRoom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Models;

namespace MES.Application.Services.SupportTicketing
{
    public class SupportTicketingRoomService : Service<SupportTicketingRoom, SupportTicketingRoomViewModel, CreateSupportTicketingRoomCommand, EditSupportTicketingRoomCommand, DeleteSupportTicketingRoomCommand>, ISupportTicketingRoomService
    {
        public SupportTicketingRoomService(ISupportTicketingRoomRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSupportTicketingRoomCommand(), new EditSupportTicketingRoomCommand(), new DeleteSupportTicketingRoomCommand())
        {
        }
    }
}
