using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Extenstions;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemModelProperty;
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
    public class SystemModelPropertyService : Service<SystemModelProperty, SystemModelPropertyViewModel, CreateSystemModelPropertyCommand, EditSystemModelPropertyCommand, DeleteSystemModelPropertyCommand>, ISystemModelPropertyService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemModelPropertyRepository _repository;
        private readonly IGlobalSearchService _globalSearchService;
        public SystemModelPropertyService(ISystemModelPropertyRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemModelPropertyCommand(), new EditSystemModelPropertyCommand(), new DeleteSystemModelPropertyCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
            _globalSearchService = globalSearchService;
        }

        public async Task<IPagedList<SystemModelPropertyViewModel>> GetAll(long modelId, int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.SystemModelId.Equals(modelId))
                .ProjectTo<SystemModelPropertyViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Name).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemModelPropertyViewModel>> GetAll(long modelId, PagedListRequestModel requestModel)
        {
            return await _repository.Get(_globalSearchService.MakeExpression<SystemModelProperty>(requestModel, nameof(SystemModelProperty.Id), "desc")).AsNoTracking()
                .Where(a => a.SystemModelId.Equals(modelId)).ProjectTo<SystemModelPropertyViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<List<SystemModelPropertyViewModel>> GetModelProperties(long modelId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.SystemModelId.Equals(modelId)).ProjectTo<SystemModelPropertyViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
