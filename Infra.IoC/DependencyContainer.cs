using MediatR;
using MES.Application.Interfaces;
using MES.Application.Services;
using MES.Domain.CommandHandlers.University;
using MES.Domain.Commands;
using MES.Domain.Commands.University;
using MES.Domain.Core.Bus;

using MES.Domain.Interfaces.University;
using MES.Infra.Bus;
using MES.Infra.Data.Context;
using MES.Infra.Data.Repository;
using MES.Infra.Data.Repository.University;
using Microsoft.Extensions.DependencyInjection;
namespace MES.IoC
{

    public class DependencyContainer
    {
        public static void RegisterServices(IServiceCollection services)
        {
            //Domain InMemoryBus MediatR
            services.AddScoped<IMediatorHandler, InMemoryBus>();

            //Domain Handlers
            services.AddScoped<IRequestHandler<CreateCourseCommand, bool>, CourseCommandHandler>();

            //Application Layer 
            services.AddScoped<ICourseService, CourseService>();

            //Infra.Data Layer
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<ApplicationDbContext>();
        }
    }

}
