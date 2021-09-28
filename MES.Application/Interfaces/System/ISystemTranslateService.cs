using MES.Application.ViewModels.System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemTranslateService
    {
        Task<SystemTranslateViewModel> Find(long id);
        Task<SystemTranslateViewModel> Find(string rowId);
        Task Create(SystemTranslateViewModel input);
        Task Edit(long id);
        Task Edit(string rowId);
        Task<List<SystemTranslateViewModel>> GetSystemTranslates();
        Task<List<SystemTranslateViewModel>> GetSystemTranslates(List<long> systemTranslateIdList);
        Task<List<TemplateSystemTranslateVM>> GetSystemTranslatesVM();
    }
}
