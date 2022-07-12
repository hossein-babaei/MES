using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Extenstions;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.Models;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemModel;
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
    public class SystemModelService : Service<SystemModel, SystemModelViewModel, CreateSystemModelCommand, EditSystemModelCommand, DeleteSystemModelCommand>, ISystemModelService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemModelRepository _repository;
        private readonly IGlobalSearchService _globalSearchService;
        public SystemModelService(ISystemModelRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemModelCommand(), new EditSystemModelCommand(), new DeleteSystemModelCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
            _globalSearchService = globalSearchService;
        }

        public async Task<IPagedList<SystemModelViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemModelViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Name).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemModelViewModel>> GetAll(PagedListRequestModel requestModel)
        {
            return await _repository.Get(_globalSearchService.MakeExpression<SystemModel>(requestModel, nameof(SystemModel.Id), "desc")).AsNoTracking()
                .ProjectTo<SystemModelViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<long?> GetIdByRowId(string rowId)
        {
            return await _repository.Get().Where(a => a.RowId.Equals(rowId)).Select(a => a.Id).FirstOrDefaultAsync();
        }

        public async Task<List<SystemModelWithPropetiesForCacheModel>> GetModelWithPropertiesForCache()
        {
            return await _repository.Get().Include(a => a.Properties_SystemModelId).AsNoTracking()
                .ProjectTo<SystemModelWithPropetiesForCacheModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
