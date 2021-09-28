using MediatR;
using MES.Application.Interfaces;
using MES.Application.Interfaces.System;
using MES.Application.Library.Localizer;
using MES.Application.Library.PresentationNotifier;
using MES.Application.Services;
using MES.Application.Services.System;
using MES.Domain.CommandHandlers.University;
using MES.Domain.Commands.University;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Interfaces.University;
using MES.Infra.Bus;
using MES.Infra.Data.Repository.System;
using MES.Infra.Data.Repository.University;
using Microsoft.Extensions.DependencyInjection;

namespace MES.IoC
{

    public class DependencyContainer
    {
        public static void RegisterServices(IServiceCollection services)
        {
            services.AddScoped<ILocalizer, Localizer>();
            services.AddSingleton<IPresentationNotifier, PresentationNotifier>();

            //Domain InMemoryBus MediatR
            services.AddScoped<IMediatorHandler, InMemoryBus>();

            //Domain Handlers
            services.AddScoped<IRequestHandler<CreateCourseCommand, bool>, CourseCommandHandler>();

            //Application Layer 
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<ISystemLanguageService, SystemLanguageService>();
            services.AddScoped<ISystemHelpService, SystemHelpService>();
            services.AddScoped<ISystemTranslateService, SystemTranslateService>();

            //Infra.Data Layer
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<ISystemLanguageRepository, SystemLanguageRepository>();
            services.AddScoped<ISystemHelpRepository, SystemHelpRepository>();
            services.AddScoped<ISystemTranslateRepository, SystemTranslateRepository>();
        }
    }

}
