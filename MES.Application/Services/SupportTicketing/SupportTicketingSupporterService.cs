using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.SupportTicketing;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.SupportTicketing
{
    public class SupportTicketingSupporterService : Service<SupportTicketingSupporter, SupportTicketingSupporterViewModel, CreateSupportTicketingSupporterCommand, EditSupportTicketingSupporterCommand, DeleteSupportTicketingSupporterCommand>, ISupportTicketingSupporterService
    {
        private readonly IMapper _autoMapper;
        private readonly IMediatorHandler _bus;
        private readonly ISupportTicketingSupporterRepository _repository;

        public SupportTicketingSupporterService(ISupportTicketingSupporterRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSupportTicketingSupporterCommand(), new EditSupportTicketingSupporterCommand(), new DeleteSupportTicketingSupporterCommand())
        {
            _bus = bus;
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> CreateSupporterCustom(CreateSupporterViewModel input)
        {
            return await _bus.SendCommand(new CreateSupportTicketingSupporterCustomCommand
            {
                FunctionIds = input.FunctionIds,
                NickName = input.NickName,
                UserId = input.UserId
            });
        }

        public async Task<List<PresentationNotifierModel>> DropSupporter(string rowId)
        {
            return await _bus.SendCommand(new DropSupporterCommand
            {
                RowId = rowId
            });
        }

        public async Task<List<PresentationNotifierModel>> EditSupporterCustom(EditSupporterViewModel input)
        {
            return await _bus.SendCommand(new EditSupportTicketingSupporterCustomCommand
            {
                FunctionIds = input.FunctionIds,
                NickName = input.NickName,
                UserId = input.UserId,
                FullName = input.FullName,
                RowId = input.RowId
            });
        }

        public async Task<SupportTicketingSupporterViewModel> GetByUserId(string userId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.UserId.Equals(userId))
                 .ProjectTo<SupportTicketingSupporterViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();
        }

        public async Task<EditSupporterViewModel> GetEditData(string rowId)
        {
            return await _repository.Get().Include(a => a.ApplicationUser).AsNoTracking().Where(a => a.RowId.Equals(rowId))
                .ProjectTo<EditSupporterViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();
        }

        public async Task<List<SupportTicketingSupporterViewModel>> GetSupporterHistory(string rowId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.ValidTo.HasValue &&
            a.UserId.Equals(_repository.Get().AsNoTracking().Where(b => b.RowId.Equals(rowId)).Select(a => a.UserId).Single()))
                .ProjectTo<SupportTicketingSupporterViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.ValidFrom).ToListAsync();
        }

        public async Task<string> GetSupporterUserId(long id)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.Id.Equals(id)).Select(a => a.UserId).FirstAsync();
        }
    }
}
