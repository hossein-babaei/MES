using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Library.Extenstions;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemHelp;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Core.Commands;
using MES.Application.Library.Enums;
using MES.Domain.Commands.System.SystemHelp.Custom;
using X.PagedList;
using MES.Domain.Interfaces;
using MES.Application.Library.ModelValidator;
using MES.Domain.Interfaces.Helpers;
using MES.Domain.Views;
using MES.Application.Library.GlobalSearch;

namespace MES.Application.Services.System
{
    public class SystemHelpService : Service<SystemHelp, SystemHelpViewModel, CreateSystemHelpCommand, EditSystemHelpCommand, DeleteSystemHelpCommand>, ISystemHelpService
    {
        private readonly ISystemHelpRepository _repository;
        private readonly IMediatorHandler _bus;
        private readonly IMapper _autoMapper;
        private readonly IDatabaseViewsRepository _viewsRepository;
        private readonly IGlobalSearchService _globalSearchService;

        public SystemHelpService(ISystemHelpRepository repository, IMediatorHandler bus, IMapper autoMapper, IDatabaseViewsRepository viewsRepository, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemHelpCommand(), new EditSystemHelpCommand(), new DeleteSystemHelpCommand())
        {
            _bus = bus;
            _repository = repository;
            _autoMapper = autoMapper;
            _viewsRepository = viewsRepository;
            _globalSearchService = globalSearchService;
        }

        public async Task<List<PresentationNotifierModel>> CreateWithLastCheck(SystemHelpViewModel model)
        {
            return await _bus.SendCommand(new CreateSystemHelpCustomCommand
            {
                Content = model.Content,
                SystemTranslateId = model.SystemTranslateId,
                UserId = model.UserId,
                ValidFrom = model.ValidFrom
            });
        }

        public async Task<List<SystemHelpViewModel>> Get(List<long> systemHelpIdList)
        {
            return await _repository.Get().AsNoTracking().Where(a => systemHelpIdList.Contains(a.Id)).ProjectTo<SystemHelpViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<IPagedList<SystemHelpManagementViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _viewsRepository.SystemHelpManagementView().AsNoTracking()
                .ProjectTo<SystemHelpManagementViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.Id).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemHelpManagementViewModel>> GetAll(PagedListRequestModel requestModel)
        {
            return await _viewsRepository.SystemHelpManagementView(_globalSearchService.MakeExpression<SystemHelpManagementView>(requestModel, nameof(SystemHelpManagementView.Id), "desc")).AsNoTracking()
                .ProjectTo<SystemHelpManagementViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<SystemHelpContentViewModel> GetHelpByKey(string key, long languageId, SystemTranslateTypes type)
        {
            return await _repository.GetHelpByKey(key, languageId, type).AsNoTracking().ProjectTo<SystemHelpContentViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();
        }

        public async Task<List<SystemHelpWithUserViewModel>> GetHelpHistory(long translateId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.SystemTranslateId.Equals(translateId))
                .ProjectTo<SystemHelpWithUserViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.ValidFrom).ToListAsync();
        }

        public async Task<List<TemplateSystemHelpVM>> GetSystemHelpVMs()
        {
            return await _repository.Get().AsNoTracking().ProjectTo<TemplateSystemHelpVM>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<PresentationNotifierModel>> UpdateRange(IEnumerable<SystemHelpViewModel> list)
        {
            List<PresentationNotifierModel> messages = new();

            foreach (var item in list)
                messages.AddRange(await _bus.SendCommand((Command)_autoMapper.Map(item, item.GetType(), typeof(DeleteSystemHelpCommand))));

            return messages;
        }
    }
}
