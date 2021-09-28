using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemTranslateService : ISystemTranslateService
    {
        private readonly ISystemTranslateRepository _repository;
        private readonly IMediatorHandler _bus;
        private readonly IMapper _autoMapper;

        public SystemTranslateService(ISystemTranslateRepository repository, IMediatorHandler bus, IMapper autoMapper)
        {
            _repository = repository;
            _bus = bus;
            _autoMapper = autoMapper;
        }

        public async Task Create(SystemTranslateViewModel input)
        {
            await _bus.SendCommand(_autoMapper.Map<CreateSystemTranslateCommand>(input));
        }

        public async Task Edit(long id)
        {
            await _bus.SendCommand(_autoMapper.Map<EditSystemTranslateCommand>(await Find(id)));
        }

        public async Task Edit(string rowId)
        {
            await _bus.SendCommand(_autoMapper.Map<EditSystemTranslateCommand>(await Find(rowId)));
        }

        public async Task<SystemTranslateViewModel> Find(long id)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemTranslateViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync(a => a.Id.Equals(id));
        }

        public async Task<SystemTranslateViewModel> Find(string rowId)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemTranslateViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync(a => a.RowId.Equals(rowId));
        }

        public async Task<List<SystemTranslateViewModel>> GetSystemTranslates()
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemTranslateViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<SystemTranslateViewModel>> GetSystemTranslates(List<long> systemTranslateIdList)
        {
            return await _repository.Get().AsNoTracking().Where(a => systemTranslateIdList.Contains(a.Id)).ProjectTo<SystemTranslateViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<TemplateSystemTranslateVM>> GetSystemTranslatesVM()
        {
            return await _repository.Get().Include(a => a.SystemLanguage).AsNoTracking().ProjectTo<TemplateSystemTranslateVM>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
