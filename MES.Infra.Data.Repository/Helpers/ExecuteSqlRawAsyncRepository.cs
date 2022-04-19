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

        public async Task<int> CreateNavigationMapTreeId(long id)
        {
            var changes = 0;
            changes += await _dbFactory.DbContext.Database.ExecuteSqlRawAsync("UPDATE NavigationMap SET IsChild=0");
            changes += await _dbFactory.DbContext.Database.ExecuteSqlRawAsync("UPDATE NavigationMap SET IsChild=1 WHERE Id NOT IN (SELECT ParentId From NavigationMap)");

            changes += await _dbFactory.DbContext.Database.ExecuteSqlRawAsync($"Update NavigationMap Set TreeId = dbo.CreateNavigationMapTreeId(Id) where Id={id}");
            return changes;
        }

        public async Task<int> CreateNavigationMapTreeId(string treeId)
        {
            var changes = 0;
            changes += await _dbFactory.DbContext.Database.ExecuteSqlRawAsync("UPDATE NavigationMap SET IsChild=0");
            changes += await _dbFactory.DbContext.Database.ExecuteSqlRawAsync("UPDATE NavigationMap SET IsChild=1 WHERE Id NOT IN (SELECT ParentId From NavigationMap)");

            changes += await _dbFactory.DbContext.Database.ExecuteSqlRawAsync($"Update NavigationMap Set TreeId = dbo.CreateNavigationMapTreeId(Id) where TreeId.IsDescendantOf('{treeId}') = 1");
            return changes;
        }

        public async Task<int> CreateSecurityRolePermissionTreeId()
        {
            return await _dbFactory.DbContext.Database.ExecuteSqlRawAsync($"Update SystemSecurityRolePermissions Set TreeId = dbo.CreateSecurityRolePermissionTreeId(Id) where TreeId='/'");
        }

        public async Task<int> CreateSecurityUserPermissionTreeId()
        {
           return await _dbFactory.DbContext.Database.ExecuteSqlRawAsync($"Update SystemSecurityUserPermissions Set TreeId = dbo.CreateSecurityUserPermissionTreeId(Id) where TreeId='/'");
        }
    }
}
