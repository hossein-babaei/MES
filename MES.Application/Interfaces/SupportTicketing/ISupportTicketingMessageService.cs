using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingMessage;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.SupportTicketing
{
    public interface ISupportTicketingMessageService : IService<SupportTicketingMessage, SupportTicketingMessageViewModel, CreateSupportTicketingMessageCommand, EditSupportTicketingMessageCommand, DeleteSupportTicketingMessageCommand>
    {
        public Task<List<SupportTicketingDetailMessageViewModel>> GetWithPage(long roomId, int skip);
    }
}
