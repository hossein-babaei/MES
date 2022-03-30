using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingRoom;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.SupportTicketing
{
    public interface ISupportTicketingRoomService : IService<SupportTicketingRoom, SupportTicketingRoomViewModel, CreateSupportTicketingRoomCommand, EditSupportTicketingRoomCommand, DeleteSupportTicketingRoomCommand>
    {
        public Task<IPagedList<SupportTicketingListViewModel>> GetAll(long supporterId, int pageNumber, int pageSize);
        public Task<IPagedList<SupportTicketingListViewModel>> GetAll(long supporterId, PagedListRequestModel requestModel, string query);
        public Task<IPagedList<UserSupportTicketingListViewModel>> GetUserTickets(string userId, byte? status, int pageNumber, int pageSize);
        public Task<IPagedList<UserSupportTicketingListViewModel>> GetUserTickets(string userId, byte? status, PagedListRequestModel requestModel, string query);
        public Task<long> GetRoomId(string rowId);
        public Task<TicketDialogViewModel> GetTicketConversation(string rowId, int skip);
        public Task<List<OpenTicketsViewModel>> GetOpenTickets(List<long> supportersId);
        public Task<List<TicketListDialogViewModel>> GetTicketDialogData(string userId);
        public Task<SupportTicketingDetailViewModel> GetTicketDetail(string rowId);
        public Task<List<PresentationNotifierModel>> SaveNewTicket(NewTicketViewModel model, string userId, long supporterId, string roomRowId, string attachmentName, string attachmentRealName);
    }
}
