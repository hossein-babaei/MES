using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingRoom;
using MES.Domain.Models;

namespace MES.Application.Interfaces.SupportTicketing
{
    public interface ISupportTicketingRoomService : IService<SupportTicketingRoom, SupportTicketingRoomViewModel, CreateSupportTicketingRoomCommand, EditSupportTicketingRoomCommand, DeleteSupportTicketingRoomCommand>
    {
    }
}
