using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageGroup;
using MES.Domain.Models.Message;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.Message
{
    public interface IMessageGroupService : IService<MessageGroup, MessageGroupViewModel, CreateMessageGroupCommand, EditMessageGroupCommand, DeleteMessageGroupCommand>
    {
        public Task<bool> Any(string rowId);
        public Task<List<MessageGroupViewModel>> FindByTitle(string key);
    }
}
