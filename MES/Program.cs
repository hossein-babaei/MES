using Helpers;
using MES.Domain.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;
using System;
using System.Diagnostics;

namespace MES
{
    public class Program
    {
        public static void Main(string[] args)
        {

            Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .CreateBootstrapLogger();

            try
            {
                Log.Information("Starting web host");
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
            catch (Exception ex)
            {
                Log.Fatal(ex, "Host terminated unexpectedly");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .UseSerilog((context, services, configuration) => configuration
                    .ReadFrom.Configuration(context.Configuration))
                    //.ReadFrom.Services(services)
                    //.Enrich.FromLogContext()
                    //.WriteTo.Console())
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
