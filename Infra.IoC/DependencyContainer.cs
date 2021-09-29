using MediatR;
using MES.Application.Interfaces;
using MES.Application.Interfaces.System;
using MES.Application.Library.Localizer;
using MES.Application.Library.PresentationNotifier;
using MES.Application.Services;
using MES.Application.Services.System;
using MES.Domain.Base.Interfaces;
using MES.Domain.CommandHandlers.System.SystemHelp;
using MES.Domain.CommandHandlers.System.SystemLanguage;
using MES.Domain.CommandHandlers.System.SystemTranslate;
using MES.Domain.CommandHandlers.University;
using MES.Domain.Commands.System.SystemHelp;
using MES.Domain.Commands.System.SystemLanguage;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Commands.University;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Interfaces.University;
using MES.Infra.Bus;
using MES.Infra.Data.Base;
using MES.Infra.Data.Context;
using MES.Infra.Data.Repository.System;
using MES.Infra.Data.Repository.University;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;

namespace MES.IoC
{

    public class DependencyContainer
    {
        public static void RegisterServices(IServiceCollection services)
        {
            services.AddScoped<Func<ApplicationDbContext>>((provider) => () => provider.GetService<ApplicationDbContext>());
            services.AddScoped<DbFactory>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<ILocalizer, Localizer>();
            services.AddSingleton<IPresentationNotifier, PresentationNotifier>();

            //Domain InMemoryBus MediatR
            services.AddScoped<IMediatorHandler, InMemoryBus>();

            //Domain Handlers
            services.AddScoped<IRequestHandler<CreateCourseCommand, bool>, CourseCommandHandler>();
            services.AddScoped<IRequestHandler<CreateSystemTranslateCommand , bool>, CreateSystemTranslateHandler>();
            services.AddScoped<IRequestHandler<EditSystemTranslateCommand, bool>, EditSystemTranslateHandler>();

            services.AddScoped<IRequestHandler<CreateSystemLanguageCommand, List<PresentationNotifierModel>>, CreateSystemLanguageHandler>();
            services.AddScoped<IRequestHandler<EditSystemLanguageCommand, List<PresentationNotifierModel>>, EditSystemLanguageHandler>();

            services.AddScoped<IRequestHandler<CreateSystemHelpCommand, List<PresentationNotifierModel>>, CreateSystemHelpHandler>();
            services.AddScoped<IRequestHandler<EditSystemHelpCommand, List<PresentationNotifierModel>>, EditSystemHelpHandler>();

            //Application Layer 
            services.AddScoped<ICourseService, CourseService>();
            //services.AddScoped<ISystemLanguageService, SystemLanguageService>();
            //services.AddScoped<ISystemHelpService, SystemHelpService>();
            services.AddScoped<ISystemTranslateService, SystemTranslateService>();

            //Infra.Data Layer
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<ISystemLanguageRepository, SystemLanguageRepository>();
            services.AddScoped<ISystemHelpRepository, SystemHelpRepository>();
            services.AddScoped<ISystemTranslateRepository, SystemTranslateRepository>();
        }
    }

}
