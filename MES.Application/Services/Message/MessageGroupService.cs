using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.Message;
using MES.Application.Library.Extenstions;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageGroup;
using MES.Domain.Commands.Message.MessageGroup.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces;
using MES.Domain.Interfaces.Message;
using MES.Domain.Models.Message;
using MES.Domain.Views;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Services.Message
{
    public class MessageGroupService : Service<MessageGroup, MessageGroupViewModel, CreateMessageGroupCommand, EditMessageGroupCommand, DeleteMessageGroupCommand>, IMessageGroupService
    {
        private readonly IMediatorHandler _bus;
        private readonly IMapper _autoMapper;
        private readonly IMessageGroupRepository _repository;
        private readonly IDatabaseViewsRepository _viewsRepository;
        private readonly IGlobalSearchService _globalSearchService;


        public MessageGroupService(IMessageGroupRepository repository, IMediatorHandler bus, IMapper autoMapper, IDatabaseViewsRepository viewsRepository, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateMessageGroupCommand(), new EditMessageGroupCommand(), new DeleteMessageGroupCommand())
        {
            _bus = bus;
            _autoMapper = autoMapper;
            _repository = repository;
            _viewsRepository = viewsRepository;
            _globalSearchService = globalSearchService;
        }

        public async Task<bool> Any(string rowId)
        {
            return await _repository.Get().AsNoTracking().AnyAsync(a => a.RowId.Equals(rowId));
        }

        public async Task<List<PresentationNotifierModel>> EditMessageGroupCustom(EditMessageGroupCustomViewModel input)
        {
            return await _bus.SendCommand(new EditMessageGroupCustomCommand
            {
                Avatar = input.Avatar,
                RowId = input.RowId,
                Title = input.Title,
                UploadPath = input.UploadPath,
                SelectedUserIds = input.SelectedUserIds
            });
        }

        public async Task<List<MessageGroupViewModel>> FindByTitle(string key)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.Title.Contains(key)).ProjectTo<MessageGroupViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<GetEditMessageGroupViewModel> GetEditMessageGroup(string id)
        {
            return await _repository.Get()
                .Include(a => a.MessageRoom).ThenInclude(a => a.MessageRoomUsers_MessageRoomId.Where(b => !b.ValidTo.HasValue)).ThenInclude(a => a.ApplicationUser)
                .Where(a => a.RowId.Equals(id)).ProjectTo<GetEditMessageGroupViewModel>(_autoMapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<IPagedList<MessageGroupViewModel>> GetManagementData(int pageNumber, int pageSize, string ownerId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.OwnerUserId.Equals(ownerId) && !a.ValidTo.HasValue).OrderBy(a => a.Title)
                .ProjectTo<MessageGroupViewModel>(_autoMapper.ConfigurationProvider).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<MessageGroupViewModel>> GetManagementData(PagedListRequestModel requestModel, string ownerId)
        {
            return await _repository.Get(_globalSearchService.MakeExpression<MessageGroup>(requestModel, nameof(MessageGroup.Id), "desc")).AsNoTracking().Where(a => !a.ValidTo.HasValue)
               .ProjectTo<MessageGroupViewModel>(_autoMapper.ConfigurationProvider)
               .OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<IPagedList<MessageGroupManagementViewModel>> GetPublicGroupManagementData(int pageNumber, int pageSize)
        {
            return await _viewsRepository.MessageGroupManagementView().AsNoTracking().Where(a => !a.ValidTo.HasValue)
                .ProjectTo<MessageGroupManagementViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Title).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<MessageGroupManagementViewModel>> GetPublicGroupManagementData(PagedListRequestModel requestModel)
        {
            return await _viewsRepository.MessageGroupManagementViewSql(_globalSearchService.MakeExpression<MessageGroupManagementView>(requestModel, nameof(MessageGroupManagementView.Id), "desc")).AsNoTracking().Where(a => !a.ValidTo.HasValue)
               .ProjectTo<MessageGroupManagementViewModel>(_autoMapper.ConfigurationProvider)
               .OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }
    }
}
