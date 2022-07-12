using AutoMapper;
using MES.Application.Interfaces.Message;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageUsersStatus;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Message;
using MES.Domain.Models.Message;

namespace MES.Application.Services.Message
{
    public class MessageUsersStatusService : Service<MessageUsersStatus, MessageUsersStatusViewModel, CreateMessageUsersStatusCommand, EditMessageUsersStatusCommand, DeleteMessageUsersStatusCommand>, IMessageUsersStatusService
    {
        public MessageUsersStatusService( IMessageUsersStatusRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateMessageUsersStatusCommand(), new EditMessageUsersStatusCommand(), new DeleteMessageUsersStatusCommand())
        {
        }
    }
}
