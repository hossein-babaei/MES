using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemLanguage;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Helpers;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemLanguageService : Service<SystemLanguage, SystemLanguageViewModel, CreateSystemLanguageCommand, EditSystemLanguageCommand, DeleteSystemLanguageCommand>, ISystemLanguageService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemLanguageRepository _repository;
        private readonly IAdvancedSearch _advancedSearch;

        public SystemLanguageService(ISystemLanguageRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IAdvancedSearch advancedSearch) : base(modelValidator, repository, bus, autoMapper, new CreateSystemLanguageCommand(), new EditSystemLanguageCommand(), new DeleteSystemLanguageCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
            _advancedSearch = advancedSearch;
        }

        public async Task<List<SystemLanguageViewModel>> GetActiveLanguages()
        {
            return await _repository.Get().AsNoTracking().Where(a => a.IsActive).ProjectTo<SystemLanguageViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Name).ToListAsync();
        }

        public async Task<long?> GetLanguageIdByCultureName(string cultureName)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.Name.Equals(cultureName)).Select(a => a.Id).FirstOrDefaultAsync();
        }

        public async Task<List<SystemLanguageViewModel>> GetSearchData(X.PagedList.PagedListRequestModel requestModel)
        {
            return await _repository.Get(_advancedSearch.MakeExpression<SystemLanguage>(requestModel, nameof(SystemLanguage.Id), "desc")).AsNoTracking()
                .ProjectTo<SystemLanguageViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<ChangeLanguageDropDownViewModel>> SystemLanguageDropdown()
        {
            return await _repository.Get().AsNoTracking().Where(a => a.IsActive).ProjectTo<ChangeLanguageDropDownViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Name).ToListAsync();
        }
    }
}
