using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemLanguageService : IService<SystemLanguage, SystemLanguageViewModel, CreateSystemTranslateCommand, EditSystemTranslateCommand, DeleteSystemTranslateCommand>
    {
        public Task<long?> GetLanguageIdByCultureName(string cultureName);
        public Task<List<SystemLanguageViewModel>> GetActiveLanguages();
        public Task<List<ChangeLanguageDropDownViewModel>> SystemLanguageDropdown();
        public Task<List<SystemLanguageViewModel>> GetSearchData(PagedListRequestModel requestModel);
    }
}
