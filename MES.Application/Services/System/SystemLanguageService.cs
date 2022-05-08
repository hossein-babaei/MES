using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemLanguage;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemLanguageService : Service<SystemLanguage, SystemLanguageViewModel, CreateSystemLanguageCommand, EditSystemLanguageCommand, DeleteSystemLanguageCommand>, ISystemLanguageService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemLanguageRepository _repository;

        public SystemLanguageService(ISystemLanguageRepository repository, IMediatorHandler bus, IMapper autoMapper, IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache) : base(memoryCache, httpContextAccessor, repository, bus, autoMapper, new CreateSystemLanguageCommand(), new EditSystemLanguageCommand(), new DeleteSystemLanguageCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<List<SystemLanguageViewModel>> GetActiveLanguages()
        {
            return await _repository.Get().AsNoTracking().Where(a => a.IsActive).ProjectTo<SystemLanguageViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Name).ToListAsync();
        }

        public async Task<long?> GetLanguageIdByCultureName(string cultureName)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.Name.Equals(cultureName)).Select(a => a.Id).FirstOrDefaultAsync();
        }

        public async Task<List<ChangeLanguageDropDownViewModel>> SystemLanguageDropdown()
        {
            return await _repository.Get().AsNoTracking().Where(a => a.IsActive).ProjectTo<ChangeLanguageDropDownViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Name).ToListAsync();
        }
    }
}
