using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter;
using MES.Domain.Models;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.SupportTicketing
{
    public interface ISupportTicketingSupporterService : IService<SupportTicketingSupporter, SupportTicketingSupporterViewModel, CreateSupportTicketingSupporterCommand, EditSupportTicketingSupporterCommand, DeleteSupportTicketingSupporterCommand>
    {
        public Task<string> GetSupporterUserId(long id);
        public Task<SupportTicketingSupporterViewModel> GetByUserId(string userId);
    }
}
