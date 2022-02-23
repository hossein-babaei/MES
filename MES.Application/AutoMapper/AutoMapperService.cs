using Microsoft.Extensions.DependencyInjection;

namespace MES.Application.AutoMapper
{
    public static class AutoMapperService
    {
        public static void RegisterAutoMapper(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(AutoMapperConfiguration));
            AutoMapperConfiguration.RegisterMappings();
        }
    }
}
