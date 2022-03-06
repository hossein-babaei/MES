using AutoMapper;
using MES.Application.Interfaces.Message;
using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.Message;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Message;

namespace MES.Application.Services.Message
{
    public class MessageService : Service<Domain.Models.Message.Message, MessageViewModel, CreateMessageCommand, EditMessageCommand, DeleteMessageCommand>, IMessageService
    {
        public MessageService(IMessageRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateMessageCommand(), new EditMessageCommand(), new DeleteMessageCommand())
        {
        }
    }
}
