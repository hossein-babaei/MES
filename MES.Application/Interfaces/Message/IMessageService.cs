using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.Message;

namespace MES.Application.Interfaces.Message
{
    public interface IMessageService : IService<Domain.Models.Message.Message, MessageViewModel, CreateMessageCommand, EditMessageCommand, DeleteMessageCommand>
    {
    }
}
