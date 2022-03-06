using System.Threading.Tasks;

namespace MES.Domain.Interfaces.Helpers
{
    public interface IExecuteSqlRawAsyncRepository
    {
        public Task<int> CreateSecurityUserPermissionTreeId();
    }
}
