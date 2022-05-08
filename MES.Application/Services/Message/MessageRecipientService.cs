using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.Message;
using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageRecipient;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Message;
using MES.Domain.Models.Message;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.Message
{
    public class MessageRecipientService : Service<MessageRecipient, MessageRecipientViewModel, CreateMessageRecipientCommand, EditMessageRecipientCommand, DeleteMessageRecipientCommand>, IMessageRecipientService
    {
        private readonly IMapper _autoMapper;
        private readonly IMessageRecipientRepository _repository;

        public MessageRecipientService(IMessageRecipientRepository repository, IMediatorHandler bus, IMapper autoMapper, IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache) : base(memoryCache, httpContextAccessor, repository, bus, autoMapper, new CreateMessageRecipientCommand(), new EditMessageRecipientCommand(), new DeleteMessageRecipientCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<List<MessageRecipientViewModel>> GetByMessageIdList(List<long> idList)
        {
            return await _repository.Get().AsNoTracking().Where(a => idList.Contains(a.MessageId)).ProjectTo<MessageRecipientViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<int> GetUnreadMessageCount(string userId)
        {
            return await _repository.Get().AsNoTracking().CountAsync(a => !a.IsRead && a.UserId.Equals(userId));
        }
    }
}
