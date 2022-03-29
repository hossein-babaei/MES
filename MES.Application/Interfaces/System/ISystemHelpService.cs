using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemHelp;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemHelpService : IService<SystemHelp, SystemHelpViewModel, CreateSystemHelpCommand, EditSystemHelpCommand, DeleteSystemHelpCommand>
    {
        Task<List<SystemHelpViewModel>> Get(List<long> systemHelpIdList);
        Task<List<PresentationNotifierModel>> CreateWithLastCheck(SystemHelpViewModel model);
        Task<IPagedList<SystemHelpManagementViewModel>> GetAll(int pageNumber, int pageSize);
        Task<IPagedList<SystemHelpManagementViewModel>> GetAll(PagedListRequestModel requestModel, string query);
        Task<List<TemplateSystemHelpVM>> GetSystemHelpVMs();
        Task<List<SystemHelpWithUserViewModel>> GetHelpHistory(long translateId);
        Task<List<PresentationNotifierModel>> UpdateRange(IEnumerable<SystemHelpViewModel> list);
        Task<SystemHelpContentViewModel> GetHelpByKey(string key, long languageId, SystemTranslateTypes type);
    }
}
