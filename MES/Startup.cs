using Helpers;
using MES.Domain.Models;
using MES.Hubs;
using MES.Infra.Data.Context;
using MES.IoC;
using MES.Mvc.Models;
using MES.Mvc.Configurations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Middlewares;
using Newtonsoft.Json.Serialization;
using Quartz;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using MediatR;
using MES.Mvc.Middlewares;
using Microsoft.AspNetCore.Server.IISIntegration;
using MES.Mvc.Filters;
using MES.Application.Library.Extensions;
using Serilog;

namespace MES
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpClient();
            services.Configure<CookieTempDataProviderOptions>(options =>
            {
                options.Cookie.IsEssential = true;
            });

            services.AddDbContext<ApplicationDbContext>((sp, options) =>
            {
                options.UseSqlServer(
                        Configuration.GetConnectionString("DefaultConnection"), opt =>
                        {
                            opt.UseHierarchyId();
                        });
                options.AddInterceptors(new WithNoLockMechanism());
                //sp.GetService<WithNoLockMechanism>();
            });

            services.AddDatabaseDeveloperPageExceptionFilter();

            services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = false;
                options.SignIn.RequireConfirmedAccount = false;
                options.SignIn.RequireConfirmedEmail = false;
                options.SignIn.RequireConfirmedPhoneNumber = true;
                options.Tokens.PasswordResetTokenProvider = TokenOptions.DefaultPhoneProvider;
            })
                .AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

            services.AddLocalization(options => options.ResourcesPath = "Resources");

            services.AddControllersWithViews(
            //    o =>
            //{
            //    o.Filters.Add<ActivityTrackingFilter>();
            //}
            )
                .AddRazorRuntimeCompilation()
                .AddViewLocalization()
                .AddDataAnnotationsLocalization(opt => { opt.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(DataAnnotationResource)); });

            services
                .AddMvc(options => options.EnableEndpointRouting = false)
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.ContractResolver = new DefaultContractResolver();
                    //options.SerializerSettings.Formatting = Formatting.Indented;
                    //options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                });

            services.AddSignalR(opt =>
            {
                opt.EnableDetailedErrors = true;
            });

            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = $"/Account/Login";
                options.LogoutPath = $"/Account/Logout";
                options.AccessDeniedPath = $"/Home/AccessDenied";
            });

            #region Quartz
            services.Configure<QuartzOptions>(Configuration.GetSection("Quartz"));

            // if you are using persistent job store, you might want to alter some options
            services.Configure<QuartzOptions>(options =>
            {
                options.Scheduling.IgnoreDuplicates = true; // default: false
                options.Scheduling.OverWriteExistingData = true; // default: true
            });

            services.AddQuartz(q =>
            {
                // handy when part of cluster or you want to otherwise identify multiple schedulers
                q.SchedulerId = "Scheduler-Core";

                // we take this from appsettings.json, just show it's possible
                // q.SchedulerName = "Quartz ASP.NET Core Sample Scheduler";

                // this is default configuration if you don't alter it
                q.UseMicrosoftDependencyInjectionJobFactory();

                // these are the defaults
                q.UseSimpleTypeLoader();
                q.UseInMemoryStore();


                q.UseDefaultThreadPool(tp =>
                {
                    tp.MaxConcurrency = 10;
                });

                //q.AddJobListener<Scheduler.JobListener>();
            });

            services.AddQuartzServer(options =>
            {
                // when shutting down we want jobs to complete gracefully
                options.WaitForJobsToComplete = true;
            });
            #endregion
            
            services.AddSession(o => {
                o.IdleTimeout = System.TimeSpan.FromDays(1);
                o.IOTimeout = System.TimeSpan.FromDays(1);
                o.Cookie.MaxAge = System.TimeSpan.FromDays(1);
                o.Cookie.IsEssential = true;
                o.Cookie.Name = "|";
            });
            services.AddDistributedMemoryCache();
            services.AddMemoryCache();

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton(HtmlEncoder.Create(allowedRanges: new[] { UnicodeRanges.BasicLatin, UnicodeRanges.Arabic }));
            services.AddSingleton<GenerateViewNotification>();
            services.AddScoped<ReadTranslates>();

            // Add Kendo UI services to the services container
            services.AddKendo();
            services.AddScoped<IAuthorizationHandler, PermissionHandler>();

            services.AddAuthorization(options =>
            {
                options.AddPolicy("Authorization", policyCorrectUser =>
                {
                    policyCorrectUser.Requirements.Add(new AuthorizationRequirement());
                });
            });

            services.AddMediatR(typeof(Startup));

            services.RegisterAutoMapper();
            RegisterServices(services);
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ApplicationDbContext db)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            //app.UseSerilogRequestLogging();

            app.UseStatusCodePages();
            app.UseHttpsRedirection();

            var supportedCultures = new List<CultureInfo>();

            var langs = db.SystemLanguage.AsNoTracking().Where(a => a.IsActive).Select(a => new { a.Id, a.Name, a.LanguageShortName }).ToList();
            if (langs.Any())
            {
                foreach (var item in langs)
                {
                    supportedCultures.Add(new CultureInfo(item.Name));
                }
            }
            else
            {
                supportedCultures.Add(new CultureInfo("en-US"));
                supportedCultures.Add(new CultureInfo("fa-IR"));
            }

            app.UseRequestLocalization(new RequestLocalizationOptions()
            {
                DefaultRequestCulture = new RequestCulture(ConfigurationManager.AppSetting["Localization:DefaultRequestCulture"]),
                SupportedCultures = supportedCultures,
                SupportedUICultures = supportedCultures,
                RequestCultureProviders = new List<IRequestCultureProvider>()
                {
                    new QueryStringRequestCultureProvider(),
                    new CookieRequestCultureProvider()
                }
            });

            app.UseWhen(context => !(context.Request.IsAjaxRequest() || context.Request.IsStaticContent()), appBuilder =>
            {
                appBuilder.UseStatusCodePagesWithReExecute("/error/{0}");
            });

            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization(); 
            
            app.UseSession();

            app.SchedulerRunner();

            //Add user fullname and avatar to session memory
            app.UseUserProfileCache();

            //Cache client side translate with "ClientSideTranslates" cache key
            app.UseClientSideTranslateCache();

            //Cache all system models and system enums to distributed cache
            app.UseSystemModelAndEnumCache();

            app.UseSystemSecurityRouteWithFunctionCache();

            //app.UseActivityTracking();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                endpoints.MapHub<ChatHub>("/chatHub");
                endpoints.MapHub<TicketHub>("/ticket-hub");
                endpoints.MapHub<SystemHub>("/system-hub");
            });
        }

        private static void RegisterServices(IServiceCollection services)
        {
            DependencyContainer.RegisterServices(services);
        }

    }
}
