using Microsoft.EntityFrameworkCore;

namespace MES.Api.Data
{
    public class ApiDbContext : DbContext
    {
        public ApiDbContext()
        {
        }

        public ApiDbContext(DbContextOptions<ApiDbContext> options)
            : base(options)
        {
        }

        public DbSet<SystemModule> SystemModule { get; set; }
        public DbSet<SystemSubModule> SystemSubModule { get; set; }
        public DbSet<SystemFunction> SystemFunction { get; set; }
        public DbSet<SystemRole> SystemRole { get; set; }
        public DbSet<SystemSecurityRolePermission> SystemSecurityRolePermissions { get; set; }
        public DbSet<SystemSecurityRolePermissionType> SystemSecurityRolePermissionType { get; set; }
        public DbSet<SystemUser> SystemUser { get; set; }
        public DbSet<SystemSecurityUserPermission> SystemSecurityUserPermissions { get; set; }
        public DbSet<SystemSecurityUserPermissionType> SystemSecurityUserPermissionType { get; set; }
    }
}
