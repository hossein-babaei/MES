using Helpers;
using MES.Data.Message;
using MES.Data.System;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;

namespace MES.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ApplicationUser> ApplicationUser { get; set; }
        public DbSet<LoginSlider> LoginSlider { get; set; }
        public DbSet<MessageHub> MessageHub { get; set; }
        public DbSet<Message.Message> Message { get; set; }
        public DbSet<MessageRecipient> MessageRecipient { get; set; }
        public DbSet<MessageHubUser> MessageHubUser { get; set; }
        public DbSet<MessageUsersStatus> MessageUsersStatuses { get; set; }
        public DbSet<NavigationMap> NavigationMap { get; set; }
        public DbSet<NavigationMapType> NavigationMapType { get; set; }
        public DbSet<SystemHelp> SystemHelp { get; set; }
        public DbSet<SystemLanguage> SystemLanguage { get; set; }
        public DbSet<SystemModule> SystemModule { get; set; }
        public DbSet<SystemSubModule> SystemSubModule { get; set; }
        public DbSet<SystemColumn> SystemColumn { get; set; }
        public DbSet<SystemFunction> SystemFunction { get; set; }
        public DbSet<SystemTranslate> SystemTranslate { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema("dbo");

            modelBuilder.Entity<SystemLanguage>().HasData(new SystemLanguage[]
            {
                new SystemLanguage{ Id = 1, IsActive = true, Name = "en-US", DisplayName = "English (United States)", NativeName = "English (United States)", LanguageShortName = "en", RegionShortName = "US", IsSystemic = true, RowId = "409f398b-5efd-4ab2-bd0c-36106b069fa6"},
                new SystemLanguage{ Id = 2, IsActive = true, Name = "fa-IR", DisplayName = "Persian (Iran)", NativeName = "فارسی (ایران)", LanguageShortName = "fa", RegionShortName = "IR", IsSystemic = true, RowId = "3f41223e-8e23-4d04-b2f4-cd109acf7ae8"}
            });

            modelBuilder.Entity<NavigationMapType>().HasData(new NavigationMapType[]
            {
                new NavigationMapType{ Id = 1, Title = "Default", IsSystemic = true, RowId = "072256ca-ff84-4b8f-814e-c5c6f994f19a"}
            });

            modelBuilder.Entity<SystemFunction>().HasOne(i => i.ApplicationUser).WithMany(a => a.SystemFunctions).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SystemFunction>().HasOne(i => i.SystemSubModule).WithMany(a => a.SystemFunctions).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SystemColumn>().HasOne(i => i.SystemFunction).WithMany(a => a.SystemColumns).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SystemSubModule>().HasOne(i => i.SystemModule).WithMany(a => a.SubModules).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SystemHelp>().HasOne(i => i.SystemTranslate).WithMany(a => a.SystemHelps).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SystemHelp>().HasOne(i => i.ApplicationUser).WithMany(a => a.SystemHelps).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SystemTranslate>().HasOne(i => i.SystemLanguage).WithMany(a => a.SystemTranslates).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<NavigationMap>().HasOne(i => i.NavigationMapType).WithMany(a => a.Navigations).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<NavigationMap>().HasOne(i => i.SystemFunction).WithMany(a => a.NavigationMaps).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<LoginSlider>().HasOne(i => i.SystemLanguage).WithMany(a => a.LoginSlider).OnDelete(DeleteBehavior.NoAction);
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
