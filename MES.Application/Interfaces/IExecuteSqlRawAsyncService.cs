using System.Threading.Tasks;

namespace MES.Application.Interfaces
{
    public interface IExecuteSqlRawAsyncService
    {
        public Task<int> CreateSecurityUserPermissionTreeId();
    }
}
