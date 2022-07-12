using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Extenstions;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemNavigationMapType;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Services.System
{
    public class SystemNavigationMapTypeService : Service<SystemNavigationMapType, SystemNavigationMapTypeViewModel, CreateSystemNavigationMapTypeCommand, EditSystemNavigationMapTypeCommand, DeleteSystemNavigationMapTypeCommand>, ISystemNavigationMapTypeService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemNavigationMapTypeRepository _repository;
        private readonly IGlobalSearchService _globalSearchService;

        public SystemNavigationMapTypeService(ISystemNavigationMapTypeRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemNavigationMapTypeCommand(), new EditSystemNavigationMapTypeCommand(), new DeleteSystemNavigationMapTypeCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
            _globalSearchService = globalSearchService;
        }

        public async Task<IPagedList<SystemNavigationMapTypeViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemNavigationMapTypeViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Title).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemNavigationMapTypeViewModel>> GetAll(PagedListRequestModel requestModel)
        {
            return await _repository.Get(_globalSearchService.MakeExpression<SystemNavigationMapType>(requestModel, nameof(SystemNavigationMapType.Id), "desc")).AsNoTracking().ProjectTo<SystemNavigationMapTypeViewModel>(_autoMapper.ConfigurationProvider)
                .OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<long> GetIdByRowId(string rowId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.RowId.Equals(rowId)).Select(a => a.Id).SingleAsync();
        }

        public async Task<List<ChangeNavigationMapDropDownViewModel>> GetNavigationMapTypeDropDownData()
        {
            return await _repository.Get().AsNoTracking().ProjectTo<ChangeNavigationMapDropDownViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Title).ToListAsync();
        }

        public async Task<string> GetSystemicNavigationMapTypeRowId()
        {
            return await _repository.Get().AsNoTracking().Where(a => a.IsSystemic).Select(a => a.RowId).SingleAsync();
        }
    }
}
