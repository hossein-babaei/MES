using MES.Application.ViewModels.System;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemLanguageService
    {
        Task<SystemLanguageViewModel> Find(long id);
        Task<SystemLanguageViewModel> Find(string rowId);
        Task<IEnumerable<SystemLanguageViewModel>> GetSystemLanguages();
        Task<IPagedList<SystemLanguageViewModel>> GetSystemLanguages(int pageNumber, int pageSize);
    }
}
