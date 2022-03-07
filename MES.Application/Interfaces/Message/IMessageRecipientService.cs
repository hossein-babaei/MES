using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageRecipient;
using MES.Domain.Models.Message;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.Message
{
    public interface IMessageRecipientService : IService<MessageRecipient, MessageRecipientViewModel, CreateMessageRecipientCommand, EditMessageRecipientCommand, DeleteMessageRecipientCommand>
    {
        public Task<List<MessageRecipientViewModel>> GetByMessageIdList(List<long> idList);
        public Task<int> GetUnreadMessageCount(string userId);
    }
}
