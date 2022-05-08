using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.SupportTicketing;
using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingMessage;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.SupportTicketing
{
    public class SupportTicketingMessageService : Service<SupportTicketingMessage, SupportTicketingMessageViewModel, CreateSupportTicketingMessageCommand, EditSupportTicketingMessageCommand, DeleteSupportTicketingMessageCommand>, ISupportTicketingMessageService
    {
        private readonly IMapper _autoMapper;
        private readonly ISupportTicketingMessageRepository _repository;
        public SupportTicketingMessageService(ISupportTicketingMessageRepository repository, IMediatorHandler bus, IMapper autoMapper, IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache) : base(memoryCache, httpContextAccessor, repository, bus, autoMapper, new CreateSupportTicketingMessageCommand(), new EditSupportTicketingMessageCommand(), new DeleteSupportTicketingMessageCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<List<SupportTicketingDetailMessageViewModel>> GetWithPage(long roomId, int skip)
        {
            return await _repository.Get().Include(a => a.ApplicationUser).AsNoTracking().Where(a => a.SupportTicketingRoomId.Equals(roomId))
                .ProjectTo<SupportTicketingDetailMessageViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.CreatedAt).Skip(skip).Take(20).ToListAsync();
        }
    }
}
