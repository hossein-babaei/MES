using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingType;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.SupportTicketing
{
    public interface ISupportTicketingTypeService : IService<SupportTicketingType, SupportTicketingTypeViewModel, CreateSupportTicketingTypeCommand, EditSupportTicketingTypeCommand, DeleteSupportTicketingTypeCommand>
    {
        public Task<IPagedList<SupportTicketingTypeViewModel>> GetAll(int pageNumber, int pageSize);
        public Task<IPagedList<SupportTicketingTypeViewModel>> GetAll(PagedListRequestModel requestModel, string query);
        public Task<List<PresentationNotifierModel>> DropType(string rowId);
        public Task<string> GetDefaultMessage(long id);
        public Task<List<SupportTicketingTypeViewModel>> GetValidTypes();
    }
}
