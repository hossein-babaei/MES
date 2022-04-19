using System.Threading.Tasks;

namespace MES.Domain.Interfaces.Helpers
{
    public interface IExecuteSqlRawAsyncRepository
    {
        public Task<int> CreateSecurityRolePermissionTreeId();
        public Task<int> CreateSecurityUserPermissionTreeId();
        public Task<int> CreateNavigationMapTreeId(long id);
        public Task<int> CreateNavigationMapTreeId(string treeId);
    }
}
