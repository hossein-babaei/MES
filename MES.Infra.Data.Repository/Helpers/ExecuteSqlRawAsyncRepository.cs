using MES.Domain.Interfaces.Helpers;
using MES.Infra.Data.Base;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace MES.Infra.Data.Repository.Helpers
{
    public class ExecuteSqlRawAsyncRepository : IExecuteSqlRawAsyncRepository
    {
        private readonly DbFactory _dbFactory;

        public ExecuteSqlRawAsyncRepository(DbFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<int> CreateSecurityUserPermissionTreeId()
        {
           return await _dbFactory.DbContext.Database.ExecuteSqlRawAsync($"Update SystemSecurityUserPermissions Set TreeId = dbo.CreateSecurityUserPermissionTreeId(Id) where TreeId='/'");
        }
    }
}
