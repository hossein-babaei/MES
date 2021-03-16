using Helpers;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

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
        public DbSet<SystemHelp> SystemHelps { get; set; }
        public DbSet<SystemLanguage> SystemLanguage { get; set; }
        public DbSet<SystemTranslate> SystemTranslate { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema("dbo");

            modelBuilder.Entity<SystemLanguage>().HasData(new SystemLanguage[]
            {
                new SystemLanguage{ Id = 1, IsActive = true, Name = "en-US", DisplayName = "English (United States)", NativeName = "English (United States)", LanguageShortName = "en", RegionShortName = "US"},
                new SystemLanguage{ Id = 2, IsActive = true, Name = "fa-IR", DisplayName = "Persian (Iran)", NativeName = "فارسی (ایران)", LanguageShortName = "fa", RegionShortName = "IR"}
            });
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
