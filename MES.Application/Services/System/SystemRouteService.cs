using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.Extenstions;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.Models;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemRoute;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Helpers;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Services.System
{
    public class SystemRouteService : Service<SystemRoute, SystemRouteViewModel, CreateSystemRouteCommand, EditSystemRouteCommand, DeleteSystemRouteCommand>, ISystemRouteService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemRouteRepository _repository;
        private readonly ISystemLanguageRepository _systemLanguageRepository;
        private readonly IGlobalSearchService _globalSearchService;

        public SystemRouteService(ISystemRouteRepository repository, IMediatorHandler bus, IMapper autoMapper, ISystemLanguageRepository systemLanguageRepository, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemRouteCommand(), new EditSystemRouteCommand(), new DeleteSystemRouteCommand())
        {
            _repository = repository;
            _autoMapper = autoMapper;
            _systemLanguageRepository = systemLanguageRepository;
            _globalSearchService = globalSearchService;
        }

        public async Task<SystemRouteFunctionRoutePairViewModel> FindFunctionIdAndRouteIdByRouteName(string displayName)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.DisplayName.Equals(displayName)).Select(a => new SystemRouteFunctionRoutePairViewModel
            {
                FunctionId = a.FunctionId,
                RouteId = a.Id
            }).FirstOrDefaultAsync();
        }

        public async Task<FunctionRouteByTypeViewModel> FunctionRouteByType(long functionId, SystemRouteTypes type)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.FunctionId.Equals(functionId) && a.Type.Equals(type))
                .ProjectTo<FunctionRouteByTypeViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();
        }

        public async Task<IPagedList<SystemRouteManagementViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _repository.Get().Include(a => a.SystemFunction).AsNoTracking().ProjectTo<SystemRouteManagementViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.DisplayName).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemRouteManagementViewModel>> GetAll(PagedListRequestModel requestModel)
        {
            return await _repository.Get(_globalSearchService.MakeExpression<SystemRoute>(requestModel, nameof(SystemRoute.Id), "desc")).Include(a => a.SystemFunction).AsNoTracking()
                .ProjectTo<SystemRouteManagementViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<List<SystemRouteViewModel>> GetRoutesWithoutFunction()
        {
            return await _repository.Get().AsNoTracking().Where(a => !a.FunctionId.HasValue).ProjectTo<SystemRouteViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.DisplayName).ToListAsync();
        }

        public async Task<List<SystemRouteViewModel>> GetRoutesWithoutFunction(long[] selectedRoutes)
        {
            return await _repository.Get().AsNoTracking().Where(a => !a.FunctionId.HasValue && selectedRoutes.Contains(a.Id)).ProjectTo<SystemRouteViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.DisplayName).ToListAsync();
        }

        public async Task<List<SystemRouteWithFunctionViewModel>> GetSystemRouteWithFunctionName()
        {
            return await _repository.Get().AsNoTracking().Include(a => a.SystemFunction)
                .Where(a => a.FunctionId.HasValue ? !a.SystemFunction.ValidTo.HasValue : true)
                .ProjectTo<SystemRouteWithFunctionViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<SystemRouteWithFunctionModel>> SystemRouteWithFunction(string languageName)
        {
            long languageId = await _systemLanguageRepository.Get().AsNoTracking().Where(a => a.Name.Equals(languageName)).Select(a => a.Id).FirstOrDefaultAsync();
            return await _repository.RouteWithFunction().AsNoTracking().Where(a => a.LanguageId.Equals(languageId) || !a.LanguageId.HasValue).ProjectTo<SystemRouteWithFunctionModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
