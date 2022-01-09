using MES.Domain.Views;
using Microsoft.EntityFrameworkCore;

namespace MES.Infra.Data.Context
{
    public partial class ApplicationDbContext 
    {
        public DbSet<SystemUserListView> SystemUserListView { get; set; }
        public DbSet<SystemSecurityRoutesView> SystemSecurityRoutesView { get; set; }
    }
}
