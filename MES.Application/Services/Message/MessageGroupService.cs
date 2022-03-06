using AutoMapper;
using MES.Application.Interfaces.Message;
using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageGroup;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Message;
using MES.Domain.Models.Message;

namespace MES.Application.Services.Message
{
    public class MessageGroupService : Service<MessageGroup, MessageGroupViewModel, CreateMessageGroupCommand, EditMessageGroupCommand, DeleteMessageGroupCommand>, IMessageGroupService
    {
        public MessageGroupService(IMessageGroupRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateMessageGroupCommand(), new EditMessageGroupCommand(), new DeleteMessageGroupCommand())
        {
        }
    }
}
