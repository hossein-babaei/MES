using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemNavigationMap;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemNavigationMapService : IService<SystemNavigationMap, SystemNavigationMapViewModel, CreateSystemNavigationMapCommand, EditSystemNavigationMapCommand, DeleteSystemNavigationMapCommand>
    {
        public Task<bool> AnyChildren(long parentId);
        public Task<List<PresentationNotifierModel>> CreateNavigationMap(CreateNavigationMapViewModel input, string culture, bool isChild);
        public Task<List<PresentationNotifierModel>> EditNavigationMap(EditNavigationMapViewModel input, string culture);
        public Task<List<NavigationMapWithTranslateViewModel>> GetTreeData(long languageId, long typeId);
        public Task<EditNavigationMapViewModel> GetEditData(long id, string culture);
        public Task<List<SystemNavigationMapViewModel>> GetListByTypeId(long typeId, int nodeLevelLimit);
        public Task<int> MaxChildSequence(long parentId);
        public Task<List<PresentationNotifierModel>> DeleteWithChild(long id);
        public Task<List<SidebarNavigationMapViewModel>> SidebarNavigationMap(long parentId);
        public Task<List<NavigationMapPartialViewModel>> GetParents(HierarchyId treeId);
        public Task<List<NavigationMapPartialViewModel>> GetChildren(long parentId);
        public Task<List<NavigationMapSearchViewModel>> GetSearchData(string keyword, long languageId, long typeId, List<long> userNavigationMapIdList);
        public Task<List<SystemNavigationMapJsonViewModel>> GetFolders();
        public Task<List<long>> GetNavigationMapIdListRelatedToReport(string reportRowId);
    }
}
