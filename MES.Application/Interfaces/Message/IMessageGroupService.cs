using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageGroup;
using MES.Domain.Models.Message;

namespace MES.Application.Interfaces.Message
{
    public interface IMessageGroupService : IService<MessageGroup, MessageGroupViewModel, CreateMessageGroupCommand, EditMessageGroupCommand, DeleteMessageGroupCommand>
    {
    }
}
