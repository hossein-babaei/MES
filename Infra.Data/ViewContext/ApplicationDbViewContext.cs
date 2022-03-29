using MES.Domain.Views;
using Microsoft.EntityFrameworkCore;

namespace MES.Infra.Data.Context
{
    public partial class ApplicationDbContext
    {
        public DbSet<MessageGroupManagementView> MessageGroupManagementView { get; set; }
        public DbSet<SchedulerActionPlanView> SchedulerActionPlanView { get; set; }
        public DbSet<SystemFunctionWithTranslateView> SystemFunctionWithTranslateView { get; set; }
        public DbSet<SystemHelpManagementView> SystemHelpManagementView { get; set; }
        public DbSet<SystemSecurityRoutesView> SystemSecurityRoutesView { get; set; }
        public DbSet<SystemUserListView> SystemUserListView { get; set; }
    }
}
