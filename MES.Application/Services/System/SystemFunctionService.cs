using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.Extenstions;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemFunction;
using MES.Domain.Commands.System.SystemFunction.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Domain.Views;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Services.System
{
    public class SystemFunctionService : Service<SystemFunction, SystemFunctionViewModel, CreateSystemFunctionCommand, EditSystemFunctionCommand, DeleteSystemFunctionCommand>, ISystemFunctionService
    {
        private readonly IMediatorHandler _bus;
        private readonly ISystemFunctionRepository _repository;
        private readonly ISystemTranslateRepository _translateRepository;
        private readonly ISystemLanguageRepository _languageRepository;
        private readonly ISystemRouteRepository _systemRouteRepository;
        private readonly IMapper _autoMapper;
        private readonly IDatabaseViewsRepository _viewsRepository;
        private readonly IGlobalSearchService _globalSearchService;

        public SystemFunctionService(ISystemFunctionRepository repository, IMediatorHandler bus, IMapper autoMapper, ISystemTranslateRepository translateRepository, ISystemLanguageRepository languageRepository, ISystemRouteRepository systemRouteRepository, IDatabaseViewsRepository viewsRepository, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemFunctionCommand(), new EditSystemFunctionCommand(), new DeleteSystemFunctionCommand())
        {
            _bus = bus;
            _repository = repository;
            _translateRepository = translateRepository;
            _languageRepository = languageRepository;
            _autoMapper = autoMapper;
            _systemRouteRepository = systemRouteRepository;
            _viewsRepository = viewsRepository;
            _globalSearchService = globalSearchService;
        }

        public async Task<List<PresentationNotifierModel>> CreateSystemFunctionWithTranslate(CreateSystemFunctionViewModel input, string creatorId, string culture)
        {
            return await _bus.SendCommand(new CreateSystemFunctionWithTranslateCommand
            {
                Code = input.Code,
                CreateDate = DateTime.Now,
                CreatorId = creatorId,
                LastModifiedDate = DateTime.Now,
                Name = input.Name,
                Predecessor = input.Predecessor,
                SubModuleId = input.SubModuleId,
                TableId = input.TableId,
                TableName = input.TableName,
                CurrentCultureName = culture,
                Routes = input.Routes,
                TranslatedName = input.TranslatedName,
                TranslateNavigationMap = input.TranslateNavigationMap
            });
        }

        public async Task<List<PresentationNotifierModel>> EditSystemFunctionWithTranslate(EditSystemFunctionViewModel input, string culture)
        {
            return await _bus.SendCommand(new EditSystemFunctionWithTranslateCommand
            {
                Code = input.Code,
                Culture = culture,
                Id = input.Id,
                Name = input.Name,
                Predecessor = input.Predecessor,
                Routes = input.Routes,
                SubModuleId = input.SubModuleId,
                TableId = input.TableId,
                TableName = input.TableName,
                TranslatedName = input.TranslatedName,
                TranslateNavigationMap = input.TranslateNavigationMap
            });
        }

        public async Task<List<SystemFunctionViewModel>> GetBySubModuleId(long subModuleId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.SubModuleId.Equals(subModuleId))
                .ProjectTo<SystemFunctionViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Name).ToListAsync();
        }

        public async Task<EditSystemFunctionViewModel> GetEditFunctionData(long id, string culture)
        {
            var item = await _repository.Get().Include(a => a.SystemSecurityRoutes_FunctionId).FirstAsync(a => a.Id.Equals(id));

            var translateInfo = await _translateRepository.Get().AsNoTracking().FirstOrDefaultAsync(
               a => a.Key.Equals(item.Name) && a.Type.Equals(SystemTranslateTypes.NavigationMap) && a.LanguageId.Equals(_languageRepository.Get().AsNoTracking().Single(a => a.Name.Equals(culture)).Id));

            return new EditSystemFunctionViewModel
            {
                Code = item.Code,
                Name = item.Name,
                Id = item.Id,
                Predecessor = item.Predecessor,
                SubModuleId = item.SubModuleId,
                TableId = item.TableId,
                TableName = item.TableName,
                Routes = item.SystemSecurityRoutes_FunctionId.Select(a => a.Id).ToArray(),
                TranslatedName = translateInfo == null ? "" : translateInfo.Value
            };
        }

        public async Task<List<FunctionIdTitlePairViewModel>> IdTitlePair(long subModuleId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.SubModuleId.Equals(subModuleId))
                .ProjectTo<FunctionIdTitlePairViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<FunctionJsonForNavigationMapViewModel>> NavigationMapFunctions()
        {
            return await _repository.Get().AsNoTracking().Select(a => new FunctionJsonForNavigationMapViewModel
            {
                Name = a.Name,
                Id = a.Id,
                Code = a.Code,
                Url = _systemRouteRepository.Get().Where(route => route.FunctionId.HasValue && route.FunctionId.Value.Equals(a.Id) && (route.Type.Equals(SystemRouteTypes.Read) || route.Type.Equals(SystemRouteTypes.Execute)))
                              .OrderBy(route => route.Type).Select(route => $"/{route.ControllerName}/{route.ActionName}{route.QueryString}|{(int)route.Type}|{route.RowId}").FirstOrDefault()
            }).OrderBy(a => a.Name).ToListAsync();
        }

        public async Task<RedirectByCodeViewModel> RedirectByCodeQuery(string code)
        {
            var function = await _repository.Get().Include(a => a.SystemSecurityRoutes_FunctionId).AsNoTracking().FirstOrDefaultAsync(a =>
           a.Code.Equals(code) && a.SystemSecurityRoutes_FunctionId == null ? false : a.SystemSecurityRoutes_FunctionId.Any(a => a.Type.Equals(SystemRouteTypes.Read) || a.Type.Equals(SystemRouteTypes.Execute)));

            if (function is null)
                return new RedirectByCodeViewModel();

            var route = function.SystemSecurityRoutes_FunctionId.OrderBy(a => a.Type).Where(a => a.Type.Equals(SystemRouteTypes.Read) || a.Type.Equals(SystemRouteTypes.Execute))
                .AsQueryable().ProjectTo<RedirectByCodeViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefault();
            return route;
        }

        public async Task<IPagedList<SystemFunctionWithTranslateViewModel>> GetWithTranslate(int pageNumber, int pageSize, long languageId)
        {
            return await _viewsRepository.SystemFunctionWithTranslateView().AsNoTracking().Where(a => a.LanguageId.Equals(languageId))
                .ProjectTo<SystemFunctionWithTranslateViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Code).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemFunctionWithTranslateViewModel>> GetWithTranslate(PagedListRequestModel requestModel, long languageId)
        {
            return await _viewsRepository.SystemFunctionWithTranslateView(_globalSearchService.MakeExpression<SystemFunctionWithTranslateView>(requestModel, nameof(SystemFunctionWithTranslateView.Code), "asc")).AsNoTracking().Where(a => a.LanguageId.Equals(languageId))
               .ProjectTo<SystemFunctionWithTranslateViewModel>(_autoMapper.ConfigurationProvider)
               .OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<bool> Any(string code)
        {
            return await _repository.Get().AsNoTracking().AnyAsync(a => a.Code.Equals(code));
        }

        public async Task<List<SupporterFunctionTreeViewModel>> GetTreeData(long languageId)
        {
            var data = await _repository.GetCreateTreeData(languageId);
            return data.AsQueryable().ProjectTo<SupporterFunctionTreeViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.TreeId).ToList();
        }

        public async Task<List<SupporterFunctionTreeViewModel>> GetTreeData(long languageId, string rowId)
        {
            var data = await _repository.GetEditTreeData(rowId, languageId);
            return data.AsQueryable().ProjectTo<SupporterFunctionTreeViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.TreeId).ToList();
        }
    }
}
