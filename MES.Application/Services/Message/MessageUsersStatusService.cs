using AutoMapper;
using MES.Application.Interfaces.Message;
using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageUsersStatus;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Message;
using MES.Domain.Models.Message;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;

namespace MES.Application.Services.Message
{
    public class MessageUsersStatusService : Service<MessageUsersStatus, MessageUsersStatusViewModel, CreateMessageUsersStatusCommand, EditMessageUsersStatusCommand, DeleteMessageUsersStatusCommand>, IMessageUsersStatusService
    {
        public MessageUsersStatusService(IHttpContextAccessor httpContextAccessor, IMessageUsersStatusRepository repository, IMediatorHandler bus, IMapper autoMapper, IMemoryCache memoryCache) : base(memoryCache, httpContextAccessor, repository, bus, autoMapper, new CreateMessageUsersStatusCommand(), new EditMessageUsersStatusCommand(), new DeleteMessageUsersStatusCommand())
        {
        }
    }
}
