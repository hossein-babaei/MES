using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.Extensions;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemNavigationMap;
using MES.Domain.Commands.System.SystemNavigationMap.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemNavigationMapService : Service<SystemNavigationMap, SystemNavigationMapViewModel, CreateSystemNavigationMapCommand, EditSystemNavigationMapCommand, DeleteSystemNavigationMapCommand>, ISystemNavigationMapService
    {
        private readonly IMediatorHandler _bus;
        private readonly IMapper _autoMapper;
        private readonly ISystemNavigationMapRepository _repository;
        private readonly ISystemTranslateRepository _translateRepository;
        private readonly ISystemLanguageRepository _languageRepository;
        private readonly ISystemRouteRepository _routeRepository;
        private readonly ISystemReportRepository _reportRepository;

        public SystemNavigationMapService(ISystemNavigationMapRepository repository, IMediatorHandler bus, IMapper autoMapper, ISystemTranslateRepository translateRepository, ISystemLanguageRepository languageRepository, ISystemRouteRepository routeRepository, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService, ISystemReportRepository reportRepository) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemNavigationMapCommand(), new EditSystemNavigationMapCommand(), new DeleteSystemNavigationMapCommand())
        {
            _bus = bus;
            _autoMapper = autoMapper;
            _repository = repository;
            _translateRepository = translateRepository;
            _languageRepository = languageRepository;
            _routeRepository = routeRepository;
            _reportRepository = reportRepository;
        }

        public async Task<bool> AnyChildren(long parentId)
        {
            return await _repository.Get().AsNoTracking().AnyAsync(a => a.ParentId.Equals(parentId));
        }

        public async Task<List<PresentationNotifierModel>> CreateNavigationMap(CreateNavigationMapViewModel input, string culture, bool isChild)
        {
            return await _bus.SendCommand(new CreateSystemNavigationMapCustomCommand
            {
                Culture = culture,
                FunctionId = input.FunctionId,
                FunctionRouteQueryString = input.FunctionRouteQueryString,
                FunctionRouteRowId = input.FunctionRouteRowId,
                FunctionRouteType = input.FunctionRouteType,
                Icon = input.Icon,
                IsChild = isChild,
                ParentId = input.ParentId,
                Sequence = input.Sequence,
                Title = input.Title,
                TranslatedTitle = input.TranslatedTitle,
                Type = input.Type,
                TypeId = input.TypeId,
                Url = input.Url
            });
        }

        public async Task<List<PresentationNotifierModel>> DeleteWithChild(long id)
        {
            return await _bus.SendCommand(new DeleteSystemNavigationMapCustomCommand { Id = id });
        }

        public async Task<List<PresentationNotifierModel>> EditNavigationMap(EditNavigationMapViewModel input, string culture)
        {
            return await _bus.SendCommand(new EditSystemNavigationMapCustomCommand
            {
                Id = input.Id,
                Culture = culture,
                FunctionId = input.FunctionId,
                FunctionRouteQueryString = input.FunctionRouteQueryString,
                FunctionRouteRowId = input.FunctionRouteRowId,
                FunctionRouteType = input.FunctionRouteType,
                Icon = input.Icon,
                ParentId = input.ParentId,
                Sequence = input.Sequence,
                Title = input.Title,
                TranslatedTitle = input.TranslatedTitle,
                Type = input.Type,
                Url = input.Url
            });
        }

        public async Task<List<NavigationMapPartialViewModel>> GetChildren(long parentId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.ParentId.Equals(parentId)).OrderBy(a => a.TreeId)
                .ProjectTo<NavigationMapPartialViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<EditNavigationMapViewModel> GetEditData(long id, string culture)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(id));

            var translateInfo = await _translateRepository.Get().AsNoTracking().SingleOrDefaultAsync(
                a => a.Key.Equals(item.Title) && a.Type.Equals(SystemTranslateTypes.NavigationMap) && a.LanguageId.Equals(_languageRepository.Get().AsNoTracking().Single(a => a.Name.Equals(culture)).Id));

            var model = new EditNavigationMapViewModel
            {
                FunctionId = item.FunctionId,
                Type = item.Type,
                Title = item.Title,
                Id = item.Id,
                ParentId = item.ParentId,
                Sequence = item.Sequence,
                Url = item.Url,
                Icon = item.Icon,
                TranslatedTitle = translateInfo == null ? "" : translateInfo.Value
            };

            var functionRoute = new SystemRoute();
            if (item.Type.Equals(NavigationMapTypes.Function))
            {
                //ViewData["Functions"] = await db.SystemFunction.AsNoTracking().OrderBy(a => a.Name).ToListAsync();
                if (item.RouteId.HasValue)
                {
                    functionRoute = await _routeRepository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(item.RouteId.Value));
                    model.FunctionRouteQueryString = item.Url.Replace($"/{functionRoute.ControllerName}/{functionRoute.ActionName}", "");
                    model.FunctionRouteRowId = functionRoute.RowId;
                    model.FunctionRouteType = functionRoute.Type;
                }
            }

            return model;
        }

        public async Task<List<SystemNavigationMapViewModel>> GetListByTypeId(long typeId, int nodeLevelLimit)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.TypeId.Equals(typeId) && a.TreeId.GetLevel() <= nodeLevelLimit).Include(a => a.SystemFunction)
                .Where(a => a.FunctionId.HasValue ? !a.SystemFunction.ValidTo.HasValue : true)
                .ProjectTo<SystemNavigationMapViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<NavigationMapPartialViewModel>> GetParents(HierarchyId treeId)
        {
            return await _repository.Get().AsNoTracking().Where(a => treeId.IsDescendantOf(a.TreeId)).OrderBy(a => a.TreeId)
                .ProjectTo<NavigationMapPartialViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<NavigationMapSearchViewModel>> GetSearchData(string keyword, long languageId, long typeId, List<long> userNavigationMapIdList)
        {
            return await _repository.GetSearchData(keyword, languageId, typeId, userNavigationMapIdList).AsNoTracking()
                .ProjectTo<NavigationMapSearchViewModel>(_autoMapper.ConfigurationProvider).Distinct().ToListAsync();
        }

        public async Task<List<SystemNavigationMapJsonViewModel>> GetFolders()
        {
            return await _repository.Get().AsNoTracking().Where(a => a.Type == NavigationMapTypes.Folder)
                .ProjectTo<SystemNavigationMapJsonViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<NavigationMapWithTranslateViewModel>> GetTreeData(long languageId, long typeId)
        {
            var data = await _repository.NavigationMapTreeData(languageId, typeId)
                .ProjectTo<NavigationMapWithTranslateViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();

            foreach (var item in data)
            {
                if (item.HasChild)
                    item.ChildCount = TreeIdExtension.GetNodeNextLevelChildCount(data, item.Id, item.LevelNo);

                if (item.ParentId == 0)
                    item.IsVisible = true;
            }

            return data;
        }

        public async Task<int> MaxChildSequence(long parentId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.ParentId.Equals(parentId)).MaxAsync(a => a.Sequence);
        }

        public async Task<List<SidebarNavigationMapViewModel>> SidebarNavigationMap(long parentId)
        {
            return await _repository.Get().Where(a => a.ParentId.Equals(parentId)).ProjectTo<SidebarNavigationMapViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Sequence).ToListAsync();
        }

        public async Task<List<long>> GetNavigationMapIdListRelatedToReport(string reportRowId)
        {
            long functionId = await _reportRepository.Get().AsNoTracking().Where(a => a.RowId.Equals(reportRowId)).Select(a => a.SystemFunctionId).SingleAsync();
            return await _repository.Get().AsNoTracking().Where(a => a.FunctionId.HasValue && a.FunctionId.Value.Equals(functionId)).Select(a => a.ParentId).ToListAsync();
        }
    }
}
