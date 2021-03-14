using Helpers;
using MES.Data;
using MES.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ReadDirectoryTag;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Unicode;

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

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    Configuration.GetConnectionString("DefaultConnection")));

            services.AddDatabaseDeveloperPageExceptionFilter();

            services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = false;
                options.User.AllowedUserNameCharacters = "0123456789";
                options.SignIn.RequireConfirmedAccount = false;
                options.SignIn.RequireConfirmedEmail = false;
                options.SignIn.RequireConfirmedPhoneNumber = true;
                options.Tokens.PasswordResetTokenProvider = TokenOptions.DefaultPhoneProvider;
            }).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

            services.AddLocalization(options => options.ResourcesPath = "Resources");

            services.AddControllersWithViews()
                .AddViewLocalization()
                .AddDataAnnotationsLocalization(opt => { opt.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(DataAnnotationResource)); });

            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = $"/Account/Login";
                options.LogoutPath = $"/Account/Logout";
                options.AccessDeniedPath = $"/Home/AccessDenied";
            });

            //services.AddSession();
            services.AddSingleton(HtmlEncoder.Create(allowedRanges: new[] { UnicodeRanges.BasicLatin, UnicodeRanges.Arabic }));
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
            app.UseStatusCodePages();
            app.UseHttpsRedirection();

            var supportedCultures = new List<CultureInfo>();

            var langs = db.SystemLanguage.AsNoTracking().Where(a => a.IsActive).Select(a => a.LanguageIsosign).ToList();
            if (langs.Any())
            {
                foreach (var item in langs)
                {
                    supportedCultures.Add(new CultureInfo(item));
                }
            }
            else
            {
                supportedCultures.Add(new CultureInfo("en"));
                supportedCultures.Add(new CultureInfo("fa"));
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

            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            //app.UseSession();

            if (env.IsDevelopment())
            {
                app.Use(async (context, next) =>
                {
                    if (!langs.Any())
                    {
                        langs.AddRange(new List<string> { "en", "fa" });
                    }
                    ReadAndInsertTag.TagList = new List<KeyValuePair<string, int>>();
                    List<ReadAndInsertTag.InputData> inputList = new List<ReadAndInsertTag.InputData>();
                    inputList.AddRange(new List<ReadAndInsertTag.InputData>
                    {
                new ReadAndInsertTag.InputData()
            {
                DirectoryPath = env.ContentRootPath,
                FileSuffix = "cshtml",
                TagName = "@Localizer",
                OpenTag = "\"",
                CloseTag = "\"",
                PhraseType = (int)SystemTranslateTypes.ViewsAndContents
            } ,
                new ReadAndInsertTag.InputData()
            {
                DirectoryPath = env.ContentRootPath,
                FileSuffix = "cshtml",
                TagName = "Localizer",
                OpenTag = "\"",
                CloseTag = "\"",
                PhraseType = (int)SystemTranslateTypes.ViewsAndContents
            } ,
                new ReadAndInsertTag.InputData()
            {
                DirectoryPath = env.ContentRootPath,
                FileSuffix = "cs",
                TagName = "Display(Name =",
                OpenTag = "\"",
                CloseTag = "\"",
                PhraseType = (int)SystemTranslateTypes.DataAnnotations
            } ,
                new ReadAndInsertTag.InputData()
            {
                DirectoryPath = env.ContentRootPath,
                FileSuffix = "cs",
                TagName = "Required(ErrorMessage =",
                OpenTag = "\"",
                CloseTag = "\"",
                PhraseType = (int)SystemTranslateTypes.DataAnnotations
            } ,
                new ReadAndInsertTag.InputData()
                {
                    DirectoryPath = env.ContentRootPath,
                    FileSuffix = "cs",
                    TagName = "[StringLength(%ErrorMessage =",
                    OpenTag = "\"",
                    CloseTag = "\"",
                    PhraseType = (int)SystemTranslateTypes.DataAnnotations
                } ,
                new ReadAndInsertTag.InputData()
            {
                DirectoryPath = env.ContentRootPath,
                FileSuffix = "cs",
                TagName = "_localizer",
                OpenTag = "\"",
                CloseTag = "\"",
                PhraseType = (int)SystemTranslateTypes.ControllerMessages
            }});

                    ReadAndInsertTag.ReadWrite(inputList, Configuration.GetConnectionString("DefaultConnection"), "SystemTranslate", "Key", "LanguageIsosign", "Type", langs);
                    await next.Invoke();
                });
            }

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
