using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemFunction;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemFunctionService : IService<SystemFunction, SystemFunctionViewModel, CreateSystemFunctionCommand, EditSystemFunctionCommand, DeleteSystemFunctionCommand>
    {
        public Task<bool> Any(string code);
        public Task<List<SupporterFunctionTreeViewModel>> GetTreeData(long languageId);
        public Task<List<SupporterFunctionTreeViewModel>> GetTreeData(long languageId, string rowId);
        public Task<List<PresentationNotifierModel>> CreateSystemFunctionWithTranslate(CreateSystemFunctionViewModel input, string creatorId, string culture);
        public Task<List<PresentationNotifierModel>> EditSystemFunctionWithTranslate(EditSystemFunctionViewModel input, string culture);
        public Task<EditSystemFunctionViewModel> GetEditFunctionData(long id, string culture);
        public Task<RedirectByCodeViewModel> RedirectByCodeQuery(string code);
        public Task<List<FunctionJsonForNavigationMapViewModel>> NavigationMapFunctions();
        public Task<List<FunctionIdTitlePairViewModel>> IdTitlePair(long subModuleId);
        public Task<List<SystemFunctionViewModel>> GetBySubModuleId(long subModuleId);
        public Task<IPagedList<SystemFunctionWithTranslateViewModel>> GetWithTranslate(int pageNumber, int pageSize, long languageId);
        public Task<IPagedList<SystemFunctionWithTranslateViewModel>> GetWithTranslate(PagedListRequestModel requestModel, string query, long languageId);
    }
}
