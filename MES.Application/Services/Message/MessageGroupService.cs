using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.Message;
using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageGroup;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Message;
using MES.Domain.Models.Message;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.Message
{
    public class MessageGroupService : Service<MessageGroup, MessageGroupViewModel, CreateMessageGroupCommand, EditMessageGroupCommand, DeleteMessageGroupCommand>, IMessageGroupService
    {
        private readonly IMapper _autoMapper;
        private readonly IMessageGroupRepository _repository;

        public MessageGroupService(IMessageGroupRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateMessageGroupCommand(), new EditMessageGroupCommand(), new DeleteMessageGroupCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<bool> Any(string rowId)
        {
            return await _repository.Get().AsNoTracking().AnyAsync(a => a.RowId.Equals(rowId));
        }

        public async Task<List<MessageGroupViewModel>> FindByTitle(string key)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.Title.Contains(key)).ProjectTo<MessageGroupViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
