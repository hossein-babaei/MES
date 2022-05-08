using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Extenstions;
using MES.Application.Library.Models;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemModel;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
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
        public SystemModelService(ISystemModelRepository repository, IMediatorHandler bus, IMapper autoMapper, IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache) : base(memoryCache, httpContextAccessor, repository, bus, autoMapper, new CreateSystemModelCommand(), new EditSystemModelCommand(), new DeleteSystemModelCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<IPagedList<SystemModelViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemModelViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Name).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemModelViewModel>> GetAll(PagedListRequestModel requestModel, string query)
        {
            return await _repository.RawSql(query).AsNoTracking()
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
