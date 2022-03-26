using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingType;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.SupportTicketing
{
    public interface ISupportTicketingTypeService : IService<SupportTicketingType, SupportTicketingTypeViewModel, CreateSupportTicketingTypeCommand, EditSupportTicketingTypeCommand, DeleteSupportTicketingTypeCommand>
    {
        public Task<List<PresentationNotifierModel>> DropType(string rowId);
        public Task<string> GetDefaultMessage(long id);
        public Task<List<SupportTicketingTypeViewModel>> GetValidTypes();
    }
}
