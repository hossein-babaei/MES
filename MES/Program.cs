using Helpers;
using MES.Domain.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Diagnostics;

namespace MES
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();

            using (var scope = host.Services.CreateScope())
            {
                var serviceProvider = scope.ServiceProvider;
                try
                {
                    var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                    var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
                    AdminUserAndRoleInit.SeedData(userManager, roleManager);

                    //var ctx = serviceProvider.GetRequiredService<IHttpContextAccessor>();

                    //if (!ctx.HttpContext.Request.Cookies.ContainsKey("NavigationMapType"))
                    //{
                    //    var db = serviceProvider.GetRequiredService<ApplicationDbContext>();
                    //    var defaultNavigationMap = db.NavigationMapType.AsNoTracking().Single(a => a.IsSystemic).RowId;
                    //    ctx.HttpContext.Response.Cookies.Append("NavigationMapType", defaultNavigationMap, new CookieOptions
                    //    {
                    //        Expires = DateTimeOffset.Now.AddDays(365),
                    //        IsEssential = true,
                    //        SameSite = SameSiteMode.Strict
                    //    });
                    //}
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                }
            }

            host.Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
