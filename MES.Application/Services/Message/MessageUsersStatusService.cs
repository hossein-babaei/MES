using AutoMapper;
using MES.Application.Interfaces.Message;
using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageUsersStatus;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Message;
using MES.Domain.Models.Message;

namespace MES.Application.Services.Message
{
    public class MessageUsersStatusService : Service<MessageUsersStatus, MessageUsersStatusViewModel, CreateMessageUsersStatusCommand, EditMessageUsersStatusCommand, DeleteMessageUsersStatusCommand>, IMessageUsersStatusService
    {
        public MessageUsersStatusService(IMessageUsersStatusRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateMessageUsersStatusCommand(), new EditMessageUsersStatusCommand(), new DeleteMessageUsersStatusCommand())
        {
        }
    }
}
