using System.Threading.Tasks;

namespace MES.Application.Interfaces.Helpers
{
    public interface IExecuteSqlRawAsyncService
    {
        public Task<int> CreateSecurityRolePermissionTreeId();
        public Task<int> CreateSecurityUserPermissionTreeId();
        public Task<int> CreateNavigationMapTreeId(long id);
        public Task<int> CreateNavigationMapTreeId(string treeId);
    }
}
