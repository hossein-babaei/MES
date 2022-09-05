using MES.Application.Interfaces.Helpers;
using MES.Domain.Interfaces.Helpers;
using System.Threading.Tasks;

namespace MES.Application.Services.Helpers
{
    public class ExecuteSqlRawAsyncService : IExecuteSqlRawAsyncService
    {
        private readonly IExecuteSqlRawAsyncRepository _repository;

        public ExecuteSqlRawAsyncService(IExecuteSqlRawAsyncRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CreateNavigationMapTreeId(long id)
        {
           return await _repository.CreateNavigationMapTreeId(id);
        }

        public async Task<int> CreateNavigationMapTreeId(string treeId)
        {
            return await _repository.CreateNavigationMapTreeId(treeId);
        }

        public async Task<int> CreateSecurityRolePermissionTreeId()
        {
            return await _repository.CreateSecurityRolePermissionTreeId();
        }

        public async Task<int> CreateSecurityUserPermissionTreeId()
        {
            return await _repository.CreateSecurityUserPermissionTreeId();
        }
    }
}
