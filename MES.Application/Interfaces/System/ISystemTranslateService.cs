using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemTranslateService : IService<SystemTranslate, SystemTranslateViewModel, CreateSystemTranslateCommand, EditSystemTranslateCommand, DeleteSystemTranslateCommand>
    {
        Task<bool> Any(string key, SystemTranslateTypes type, long languageId);
        Task<bool> Any(long id, string key, SystemTranslateTypes type, long languageId);
        Task<List<PresentationNotifierModel>> EditMassTranslation(MassTranslationViewModel input);
        Task<List<(string Key, string Translate)>> GetTranslatesByKeys(List<string> translateKeys, SystemTranslateTypes type, long languageId, string keySalt = "");
        Task<List<ClientSideTranslatesVM>> GetClientSideTranslates(List<string> translateKeys);
        Task<List<SystemTranslateViewModel>> GetSystemTranslates(long languageId);
        Task<List<SystemTranslateViewModel>> GetSystemTranslates(List<long> systemTranslateIdList);
        Task<List<TemplateSystemTranslateViewModel>> GetSystemTranslatesVM();
        Task<List<PresentationNotifierModel>> UpdateRange(IEnumerable<SystemTranslateViewModel> list);
        Task<List<PresentationNotifierModel>> CreateSystemTranslateForNewLanguage(long newLanguageId);
        Task<SystemTranslateManagementViewModel> GetManagementItem(string rowId);
        Task<IPagedList<SystemTranslateManagementViewModel>> GetManagementData(int pageNumber, int pageSize);
        Task<IPagedList<SystemTranslateManagementViewModel>> GetManagementData(PagedListRequestModel requestModel);
        Task<MassTranslationViewModel> GetMassEditItem(string rowId);
        Task<List<SystemTranslateViewModel>> GetMassEditData(string key, long languageId);
        Task<IPagedList<MassTranslationViewModel>> GetMassTranslationData(int pageNumber, int pageSize);
        Task<IPagedList<MassTranslationViewModel>> GetMassTranslationData(PagedListRequestModel requestModel, string query);
        Task<List<GroupTranslateViewModel>> GetGroupTranslateData(string keyword, long languageId);
        Task<List<PresentationNotifierModel>> SaveGroupTranslate(string idList, string newTranslate);
    }
}
