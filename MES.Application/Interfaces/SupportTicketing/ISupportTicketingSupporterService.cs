using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.SupportTicketing
{
    public interface ISupportTicketingSupporterService : IService<SupportTicketingSupporter, SupportTicketingSupporterViewModel, CreateSupportTicketingSupporterCommand, EditSupportTicketingSupporterCommand, DeleteSupportTicketingSupporterCommand>
    {
        public Task<List<PresentationNotifierModel>> CreateSupporterCustom(CreateSupporterViewModel input);
        public Task<List<PresentationNotifierModel>> DropSupporter(string rowId);
        public Task<List<PresentationNotifierModel>> EditSupporterCustom(EditSupporterViewModel input);
        public Task<string> GetSupporterUserId(long id);
        public Task<SupportTicketingSupporterViewModel> GetByUserId(string userId);
        public Task<List<SupportTicketingSupporterViewModel>> GetSupporterHistory(string rowId);
        public Task<EditSupporterViewModel> GetEditData(string rowId);
    }
}
