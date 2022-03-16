using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.SupportTicketing;
using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.SupportTicketing
{
    public class SupportTicketingSupporterService : Service<SupportTicketingSupporter, SupportTicketingSupporterViewModel, CreateSupportTicketingSupporterCommand, EditSupportTicketingSupporterCommand, DeleteSupportTicketingSupporterCommand>, ISupportTicketingSupporterService
    {
        private readonly IMapper _autoMapper;
        private readonly ISupportTicketingSupporterRepository _repository;

        public SupportTicketingSupporterService(ISupportTicketingSupporterRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSupportTicketingSupporterCommand(), new EditSupportTicketingSupporterCommand(), new DeleteSupportTicketingSupporterCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<SupportTicketingSupporterViewModel> GetByUserId(string userId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.UserId.Equals(userId))
                 .ProjectTo<SupportTicketingSupporterViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();
        }

        public async Task<string> GetSupporterUserId(long id)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.Id.Equals(id)).Select(a => a.UserId).FirstAsync();
        }
    }
}
