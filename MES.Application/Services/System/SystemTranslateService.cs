using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Core.Bus;
using MES.Domain.Core.Commands;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Services.System
{
    public class SystemTranslateService : Service<SystemTranslate, SystemTranslateViewModel, CreateSystemTranslateCommand, EditSystemTranslateCommand, DeleteSystemTranslateCommand>, ISystemTranslateService
    {
        private readonly IMapper _autoMapper;
        private readonly IMediatorHandler _bus;
        private readonly ISystemTranslateRepository _repository;

        public SystemTranslateService(ISystemTranslateRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemTranslateCommand(), new EditSystemTranslateCommand(), new DeleteSystemTranslateCommand())
        {
            _bus = bus;
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<List<ClientSideTranslatesVM>> GetClientSideTranslates(List<string> translateKeys)
        {
            return await _repository.Get().Include(a => a.SystemLanguage).AsNoTracking()
                .Where(a => translateKeys.Contains(a.Key) && a.Type.Equals(SystemTranslateTypes.ViewsAndContents))
                .ProjectTo<ClientSideTranslatesVM>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<SystemTranslateViewModel>> GetSystemTranslates(List<long> systemTranslateIdList)
        {
            return await _repository.Get().AsNoTracking().Where(a => systemTranslateIdList.Contains(a.Id)).ProjectTo<SystemTranslateViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<TemplateSystemTranslateVM>> GetSystemTranslatesVM()
        {
            return await _repository.Get().Include(a => a.SystemLanguage).AsNoTracking().ProjectTo<TemplateSystemTranslateVM>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<(string Key, string Translate)>> GetTranslatesByKeys(List<string> translateKeys, SystemTranslateTypes type, long languageId, string keySalt = "")
        {
            return await _repository.Get().AsNoTracking().Where(a => translateKeys.Contains(a.Key) && a.Type.Equals(type) && a.LanguageId.Equals(languageId))
                .Select<SystemTranslate, (string Key, string Translate)>(a => new(keySalt + a.Key, a.Value)).ToListAsync();
        }

        public async Task<List<PresentationNotifierModel>> UpdateRange(IEnumerable<SystemTranslateViewModel> list)
        {
            List<PresentationNotifierModel> messages = new();

            foreach (var item in list)
                messages.AddRange(await _bus.SendCommand((Command)_autoMapper.Map(item, item.GetType(), typeof(DeleteSystemTranslateCommand))));

            return messages;
        }
    }
}
