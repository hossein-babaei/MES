using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.Helpers;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.Helpers;
using MES.Application.ViewModels.StoredProcedure;
using MES.Domain.Interfaces.Helpers;
using MES.Domain.Models.StoredProcedure;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Services.Helpers
{
    public class StoredProcedureService : IStoredProcedureService
    {
        private readonly IMapper _autoMapper;
        private readonly IStoredProcedureRepository _repository;
        private readonly IGlobalSearchService _globalSearchService;

        public StoredProcedureService(IMapper autoMapper, IStoredProcedureRepository repository, IGlobalSearchService globalSearchService)
        {
            _autoMapper = autoMapper;
            _repository = repository;
            _globalSearchService = globalSearchService;
        }

        public async Task<List<StoredProcedureDetailViewModel>> StoredProcedureDetails(string name)
        {
            var data = await _repository.GetStoredProcedureDetails(name).ProjectTo<StoredProcedureDetailViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
            foreach (var item in data)
                item.ParameterType = SqlServerDataTypeMapper.Map(item.ParameterType);

            return data;
        }

        public async Task<List<StoredProcedureMasterViewModel>> StoredProcedures()
        {
            return await _repository.GetStoredProcedures().ProjectTo<StoredProcedureMasterViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<IPagedList<StoredProcedureMasterViewModel>> StoredProcedures(PagedListRequestModel requestModel)
        {
            return await _repository.GetStoredProcedures().Where(_globalSearchService.MakeExpression<StoredProcedureMaster>(requestModel, nameof(StoredProcedureMaster.Name), "desc"))
             .ProjectTo<StoredProcedureMasterViewModel>(_autoMapper.ConfigurationProvider).ToPagedListAsync(requestModel);
        }

        public async Task<IPagedList<StoredProcedureMasterViewModel>> StoredProcedures(int pageNumber, int pageSize)
        {
            return await _repository.GetStoredProcedures().ProjectTo<StoredProcedureMasterViewModel>(_autoMapper.ConfigurationProvider).ToPagedListAsync(pageNumber, pageSize);
        }
    }
}
