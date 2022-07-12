using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.SupportTicketing;
using MES.Application.Library.Enums;
using MES.Application.Library.Extenstions;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingRoom;
using MES.Domain.Commands.SupportTicketing.SupportTicketingRoom.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Models;
using MES.Domain.Views;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Services.SupportTicketing
{
    public class SupportTicketingRoomService : Service<SupportTicketingRoom, SupportTicketingRoomViewModel, CreateSupportTicketingRoomCommand, EditSupportTicketingRoomCommand, DeleteSupportTicketingRoomCommand>, ISupportTicketingRoomService
    {
        private readonly IMapper _autoMapper;
        private readonly IMediatorHandler _bus;
        private readonly ISupportTicketingRoomRepository _repository;
        private readonly ISupportTicketingMessageRepository _supportTicketingMessageRepository;
        private readonly ISupportTicketingSupporterRepository _supportTicketingSupporterRepository;
        private readonly IDatabaseViewsRepository _viewsRepository;
        private readonly IGlobalSearchService _globalSearchService;

        public SupportTicketingRoomService(ISupportTicketingRoomRepository repository, IMediatorHandler bus, IMapper autoMapper, ISupportTicketingMessageRepository supportTicketingMessageRepository, ISupportTicketingSupporterRepository supportTicketingSupporterRepository, IDatabaseViewsRepository viewsRepository, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSupportTicketingRoomCommand(), new EditSupportTicketingRoomCommand(), new DeleteSupportTicketingRoomCommand())
        {
            _bus = bus;
            _autoMapper = autoMapper;
            _repository = repository;
            _supportTicketingMessageRepository = supportTicketingMessageRepository;
            _supportTicketingSupporterRepository = supportTicketingSupporterRepository;
            _viewsRepository = viewsRepository;
            _globalSearchService = globalSearchService;
        }

        public async Task<IPagedList<SupportTicketingListViewModel>> GetAll(long supporterId, int pageNumber, int pageSize)
        {
            return await _viewsRepository.SupportTicketingListView().AsNoTracking().Where(a => a.SupporterId.Equals(supporterId))
                .ProjectTo<SupportTicketingListViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.UpdatedAt).ThenBy(a => a.Status).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SupportTicketingListViewModel>> GetAll(long supporterId, PagedListRequestModel requestModel)
        {
            return await _viewsRepository.SupportTicketingListView(_globalSearchService.MakeExpression<SupportTicketingListView>(requestModel, nameof(SupportTicketingListView.Id), "desc")).AsNoTracking().Where(a => a.SupporterId.Equals(supporterId))
                .ProjectTo<SupportTicketingListViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<List<OpenTicketsViewModel>> GetOpenTickets(List<long> supportersId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.Status.Equals((byte)SupportTicketingStatus.Open) &&
                supportersId.Contains(a.SupporterId)).GroupBy(a => a.SupporterId)
                .Select(a => new OpenTicketsViewModel
                {
                    SupporterId = a.Key,
                    Count = a.Count()
                }).ToListAsync();
        }

        public async Task<long> GetRoomId(string rowId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.RowId.Equals(rowId)).Select(a => a.Id).FirstAsync();
        }

        public async Task<TicketDialogViewModel> GetTicketConversation(string rowId, int skip)
        {
            var roomInfo = await _repository.Get().Include(a => a.SupportTicketingType).Include(a => a.Supporter).FirstOrDefaultAsync(a => a.RowId.Equals(rowId));
            var query = _supportTicketingMessageRepository.Get().AsNoTracking().Where(a => a.SupportTicketingRoomId.Equals(roomInfo.Id)).ProjectTo<SupportTicketingMessageViewModel>(_autoMapper.ConfigurationProvider);
            return new TicketDialogViewModel
            {
                Messages = await query.OrderByDescending(a => a.CreatedAt).Skip(skip).Take(20).ToListAsync(),
                TotalCount = await query.CountAsync(),
                RoomRowId = roomInfo.RowId,
                Subject = roomInfo.Subject,
                StartedByUserId = roomInfo.StartedByUserId,
                RoomSupporterUserId = roomInfo.Supporter.UserId,
                TicketTypeTitle = roomInfo.SupportTicketingType.Title
            };
        }

        public async Task<SupportTicketingDetailViewModel> GetTicketDetail(string rowId)
        {
            var data = await _repository.GetTicketDetail(rowId).AsNoTracking().ProjectTo<SupportTicketingDetailViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();

            data.Messages = await _supportTicketingMessageRepository.Get().Include(a => a.ApplicationUser).AsNoTracking().Where(a => a.SupportTicketingRoomId.Equals(data.Id))
                .ProjectTo<SupportTicketingDetailMessageViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.CreatedAt).Take(20).ToListAsync();
            return data;
        }

        public async Task<List<TicketListDialogViewModel>> GetTicketDialogData(string userId)
        {
            var supporterId = await _supportTicketingSupporterRepository.Get().AsNoTracking().Where(a => a.UserId.Equals(userId)).Select(a => a.Id).FirstOrDefaultAsync();

            var openTickets = await _repository.Get().AsNoTracking()
                .Where(a => (a.StartedByUserId.Equals(userId) || a.SupporterId.Equals(supporterId)) && a.Status.Equals(SupportTicketingStatus.Open))
                .ProjectTo<TicketListDialogViewModel>(_autoMapper.ConfigurationProvider)
                .OrderByDescending(a => a.UpdatedAt).ToListAsync();

            return openTickets;
        }

        public async Task<IPagedList<UserSupportTicketingListViewModel>> GetUserTickets(string userId, byte? status, int pageNumber, int pageSize)
        {
            var q = _viewsRepository.UserSupportTicketingListView().AsNoTracking().Where(a => a.StartedByUserId.Equals(userId))
                .ProjectTo<UserSupportTicketingListViewModel>(_autoMapper.ConfigurationProvider);

            if (status.HasValue)
                q = q.Where(a => a.Status.Equals(status.Value));

            return await q.OrderByDescending(a => a.UpdatedAt).ThenBy(a => a.Status).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<UserSupportTicketingListViewModel>> GetUserTickets(string userId, byte? status, PagedListRequestModel requestModel)
        {
            var q = _viewsRepository.UserSupportTicketingListView(_globalSearchService.MakeExpression<UserSupportTicketingListView>(requestModel, nameof(UserSupportTicketingListView.Id), "desc")).AsNoTracking().Where(a => a.StartedByUserId.Equals(userId))
                .ProjectTo<UserSupportTicketingListViewModel>(_autoMapper.ConfigurationProvider);

            if (status.HasValue)
                q = q.Where(a => a.Status.Equals(status.Value));

            return await q.OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<List<PresentationNotifierModel>> SaveNewTicket(NewTicketViewModel model, string userId, long supporterId, string roomRowId, string attachmentName, string attachmentRealName)
        {
            return await _bus.SendCommand(new SaveNewTicketCommand
            {
                Content = model.Content,
                FunctionId = model.FunctionId,
                Subject = model.Subject,
                SubModuleId = model.SubModuleId,
                SuppoorterId = supporterId,
                SupportTicketingTypeId = model.SupportTicketingTypeId,
                UserId = userId,
                RoomRowId = roomRowId,
                AttachmentName = attachmentName,
                AttachmentRealName = attachmentRealName
            });
        }
    }
}
