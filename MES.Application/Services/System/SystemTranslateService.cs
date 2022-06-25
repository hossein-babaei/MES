using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Commands.System.SystemTranslate.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Core.Commands;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using MES.Application.Library.Extenstions;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;
using MES.Application.Library.ModelValidator;
using MES.Application.Interfaces;
using System.Linq.Expressions;
using System;
using MES.Domain.Interfaces.Helpers;

namespace MES.Application.Services.System
{
    public class SystemTranslateService : Service<SystemTranslate, SystemTranslateViewModel, CreateSystemTranslateCommand, EditSystemTranslateCommand, DeleteSystemTranslateCommand>, ISystemTranslateService
    {
        private readonly IMapper _autoMapper;
        private readonly IMediatorHandler _bus;
        private readonly ISystemTranslateRepository _repository;
        private readonly IModelStateValidator _modelValidator;
        private readonly IAdvancedSearch _advancedSearch;

        public SystemTranslateService(IModelStateValidator modelValidator, ISystemTranslateRepository repository, IMediatorHandler bus, IMapper autoMapper, IAdvancedSearch advancedSearch) : base(modelValidator, repository, bus, autoMapper, new CreateSystemTranslateCommand(), new EditSystemTranslateCommand(), new DeleteSystemTranslateCommand())
        {
            _bus = bus;
            _autoMapper = autoMapper;
            _repository = repository;
            _modelValidator = modelValidator;
            _advancedSearch = advancedSearch;
        }

        public async Task<bool> Any(string key, SystemTranslateTypes type, long languageId)
        {
            return await _repository.Get().AnyAsync(a => a.Key.Equals(key) && a.Type.Equals(type) && a.LanguageId.Equals(languageId));
        }

        public async Task<bool> Any(long id, string key, SystemTranslateTypes type, long languageId)
        {
            return await _repository.Get().AnyAsync(a => a.Key.Equals(key) && a.Type.Equals(type) && a.LanguageId.Equals(languageId) && !a.Id.Equals(id));
        }

        public async Task<List<PresentationNotifierModel>> CreateSystemTranslateForNewLanguage(long newLanguageId)
        {
            return await _bus.SendCommand(new CreateSystemTranslateForNewLanguageCommand { LanguageId = newLanguageId });
        }

        public async Task<List<ClientSideTranslatesVM>> GetClientSideTranslates(List<string> translateKeys)
        {
            return await _repository.Get().Include(a => a.SystemLanguage).AsNoTracking()
                .Where(a => translateKeys.Contains(a.Key) && a.Type.Equals(SystemTranslateTypes.ViewsAndContents))
                .ProjectTo<ClientSideTranslatesVM>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<GroupTranslateViewModel>> GetGroupTranslateData(string keyword, long languageId)
        {
            var data = await _repository.Get().Include(a => a.SystemLanguage)
               .Where(a => a.Key.Contains("**") && a.SystemType.Value.Equals(SystemTranslateSystemTypes.AnnotationDisplayName) && a.LanguageId.Value.Equals(languageId))
               .Select(a => new GroupTranslateViewModel
               {
                   Id = a.Id,
                   Key = a.Key,
                   Value = string.IsNullOrEmpty(a.Value) ? "---" : a.Value,
                   Language = $"{a.SystemLanguage.Name}"
               })
               .ToListAsync();

            foreach (var item in data.AsParallel())
            {
                var arr = item.Key.Split("**");
                item.Model = arr[0];
                item.Key = arr[1];
            }

            data = data.Where(a => a.Key.ToLowerInvariant().Equals(keyword.ToLowerInvariant())).ToList();

            return data;
        }

        public async Task<IPagedList<SystemTranslateManagementViewModel>> GetManagementData(int pageNumber, int pageSize)
        {
            return await _repository.Get().Include(a => a.SystemLanguage).AsNoTracking()
                .ProjectTo<SystemTranslateManagementViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.Id).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemTranslateManagementViewModel>> GetManagementData(PagedListRequestModel requestModel)
        {
            var a = _repository.Get(o => o.SystemType == SystemTranslateSystemTypes.AnnotationDisplayName);
            return await _repository.Get(_advancedSearch.MakeExpression<SystemTranslate>(requestModel, nameof(SystemTranslate.Key), "desc")).Include(a => a.SystemLanguage).AsNoTracking()
                .ProjectTo<SystemTranslateManagementViewModel>(_autoMapper.ConfigurationProvider)
                .OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<SystemTranslateManagementViewModel> GetManagementItem(string rowId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.RowId.Equals(rowId)).ProjectTo<SystemTranslateManagementViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();
        }

        public async Task<MassTranslationViewModel> GetMassEditItem(string rowId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.RowId.Equals(rowId)).ProjectTo<MassTranslationViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();
        }

        public async Task<List<PresentationNotifierModel>> EditMassTranslation(MassTranslationViewModel input)
        {
            return await _bus.SendCommand(new EditMassTranslationCommand { Key = input.Key, RowId = input.RowId, Value = input.Value });
        }

        public async Task<IPagedList<MassTranslationViewModel>> GetMassTranslationData(int pageNumber, int pageSize)
        {
            return await _repository.Get().Include(a => a.SystemLanguage).AsNoTracking()
                   .Select(a => new
                   {
                       Key = a.Key.IndexOf("**") < 0 ? a.Key : a.Key.Substring(a.Key.IndexOf("**") + 2, a.Key.Length - (a.Key.IndexOf("**") + 2)),
                       LanguageId = a.LanguageId,
                       LanguageName = a.SystemLanguage.Name,
                       RegionShortName = a.SystemLanguage.RegionShortName
                   }).Distinct()
                .Select(a => new MassTranslationViewModel
                {
                    Key = a.Key,
                    LanguageName = a.LanguageName,
                    RegionShortName = a.RegionShortName,
                    Value = _repository.Get().Where(b => b.Key.Equals(a.Key) && b.LanguageId == a.LanguageId).Select(b => b.Value).First(),
                    RowId = _repository.Get().Where(b => b.Key.Equals(a.Key) && b.LanguageId == a.LanguageId).Select(b => b.RowId).First(),
                }).OrderByDescending(a => a.Key).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<MassTranslationViewModel>> GetMassTranslationData(PagedListRequestModel requestModel, string query)
        {
            return await _repository.RawSql(query).Include(a => a.SystemLanguage).AsNoTracking()
                   .Select(a => new
                   {
                       Key = a.Key.IndexOf("**") < 0 ? a.Key : a.Key.Substring(a.Key.IndexOf("**") + 2, a.Key.Length - (a.Key.IndexOf("**") + 2)),
                       LanguageId = a.LanguageId,
                       LanguageName = a.SystemLanguage.Name,
                       RegionShortName = a.SystemLanguage.RegionShortName
                   }).Distinct()
                .Select(a => new MassTranslationViewModel
                {
                    Key = a.Key,
                    LanguageName = a.LanguageName,
                    RegionShortName = a.RegionShortName,
                    Value = _repository.Get().Where(b => b.Key.Equals(a.Key) && b.LanguageId == a.LanguageId).Select(b => b.Value).First(),
                    RowId = _repository.Get().Where(b => b.Key.Equals(a.Key) && b.LanguageId == a.LanguageId).Select(b => b.RowId).First(),
                }).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<List<SystemTranslateViewModel>> GetSystemTranslates(List<long> systemTranslateIdList)
        {
            return await _repository.Get().AsNoTracking().Where(a => systemTranslateIdList.Contains(a.Id)).ProjectTo<SystemTranslateViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<SystemTranslateViewModel>> GetSystemTranslates(long languageId)
        {
            var query = _repository.Get().AsNoTracking().Where(a => !string.IsNullOrWhiteSpace(a.Value)).AsQueryable();

            if (languageId != 0)
                query = query.Where(a => a.LanguageId.Equals(languageId));

            return await query.ProjectTo<SystemTranslateViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<TemplateSystemTranslateViewModel>> GetSystemTranslatesVM()
        {
            return await _repository.Get().Include(a => a.SystemLanguage).AsNoTracking().ProjectTo<TemplateSystemTranslateViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<(string Key, string Translate)>> GetTranslatesByKeys(List<string> translateKeys, SystemTranslateTypes type, long languageId, string keySalt = "")
        {
            return await _repository.Get().AsNoTracking().Where(a => translateKeys.Contains(a.Key) && a.Type.Equals(type) && a.LanguageId.Equals(languageId))
                .Select<SystemTranslate, (string Key, string Translate)>(a => new(keySalt + a.Key, a.Value)).ToListAsync();
        }

        public async Task<List<PresentationNotifierModel>> SaveGroupTranslate(string idList, string newTranslate)
        {
            return await _bus.SendCommand(new GroupAnnotationUpdateCommand
            {
                IdList = idList,
                NewTranslate = newTranslate
            });
        }

        public async Task<List<PresentationNotifierModel>> UpdateRange(IEnumerable<SystemTranslateViewModel> list)
        {
            List<PresentationNotifierModel> messages = new();

            foreach (var item in list)
            {
                var modelState = _modelValidator.ValidateUpdate(item);

                if (!modelState.Any())
                    messages.AddRange(await _bus.SendCommand((Command)_autoMapper.Map(item, item.GetType(), typeof(DeleteSystemTranslateCommand))));
                else
                    messages.AddRange(modelState);
            }
            return messages;
        }

        public async Task<List<SystemTranslateViewModel>> GetMassEditData(string key, long languageId)
        {
            return await _repository.Get().AsNoTracking()
                .Where(a => a.Key.Contains($"**{key}") || a.Key.Equals(key) && a.LanguageId.Equals(languageId))
                .ProjectTo<SystemTranslateViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
