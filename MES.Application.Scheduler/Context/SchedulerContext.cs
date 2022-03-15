using MES.Application.Library.Configurations;
using MES.Application.Scheduler.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;

namespace MES.Application.Scheduler.Context
{
    public class SchedulerContext : DbContext
    {
        public SchedulerContext()
        {

        }

        public SchedulerContext(DbContextOptions<SchedulerContext> options)
            : base(options)
        {
        }

        public DbSet<SchedulerAction> SchedulerAction { get; set; }
        public DbSet<SchedulerActionPlan> SchedulerActionPlan { get; set; }
        public DbSet<SchedulerPlan> SchedulerPlan { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder builder)
        {
            if (!builder.IsConfigured)
            {
                builder.UseSqlServer(ConfigurationManager.AppSetting["ConnectionStrings:DefaultConnection"]);
            }

            base.OnConfiguring(builder);
        }
    }
}
