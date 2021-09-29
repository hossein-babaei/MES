using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Services.System
{
    public class SystemTranslateService : Service<SystemTranslate, SystemTranslateViewModel, CreateSystemTranslateCommand, EditSystemTranslateCommand>, ISystemTranslateService
    {
        private readonly IMediatorHandler _bus;
        private readonly IMapper _autoMapper;
        private readonly ISystemTranslateRepository _repository;

        public SystemTranslateService(ISystemTranslateRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemTranslateCommand(), new EditSystemTranslateCommand())
        {
            _bus = bus;
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<List<SystemTranslateViewModel>> GetSystemTranslates(List<long> systemTranslateIdList)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemTranslateViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<TemplateSystemTranslateVM>> GetSystemTranslatesVM()
        {
            return await _repository.Get().Include(a => a.SystemLanguage).AsNoTracking().ProjectTo<TemplateSystemTranslateVM>(_autoMapper.ConfigurationProvider).ToListAsync();
        }



        //public async Task<List<PresentationNotifierModel>> Edit(long id)
        //{
        //   return await _bus.SendCommand(_autoMapper.Map<EditSystemTranslateCommand>(await Find(id)));
        //}

        //public async Task<List<PresentationNotifierModel>> Edit(string rowId)
        //{
        //    return await _bus.SendCommand(_autoMapper.Map<EditSystemTranslateCommand>(await Find(rowId)));
        //}

        //public async Task<SystemTranslateViewModel> Find(long id)
        //{
        //    return await _repository.Get().AsNoTracking().ProjectTo<SystemTranslateViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync(a => a.Id.Equals(id));
        //}

        //public async Task<SystemTranslateViewModel> Find(string rowId)
        //{
        //    return await _repository.Get().AsNoTracking().ProjectTo<SystemTranslateViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync(a => a.RowId.Equals(rowId));
        //}

        //public async Task<List<SystemTranslateViewModel>> GetSystemTranslates()
        //{
        //    return await _repository.Get().AsNoTracking().ProjectTo<SystemTranslateViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        //}

        //public async Task<List<SystemTranslateViewModel>> GetSystemTranslates(List<long> systemTranslateIdList)
        //{
        //    return await _repository.Get().AsNoTracking().Where(a => systemTranslateIdList.Contains(a.Id)).ProjectTo<SystemTranslateViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        //}

        //public async Task<List<TemplateSystemTranslateVM>> GetSystemTranslatesVM()
        //{
        //    return await _repository.Get().Include(a => a.SystemLanguage).AsNoTracking().ProjectTo<TemplateSystemTranslateVM>(_autoMapper.ConfigurationProvider).ToListAsync();
        //}
    }
}
