using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

namespace MES.Mvc.Middlewares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class SystemModelAndEnumCache
    {
        private readonly RequestDelegate _next;

        public SystemModelAndEnumCache(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext, IDistributedCache distributedCache, ISystemModelService systemModelService, ISystemEnumService systemEnumService)
        {
            var modelsCache = distributedCache.GetString(DistributedCacheIds.SystemModels.ToString());
            if (modelsCache is null)
            {
                var data = JsonConvert.SerializeObject(await systemModelService.GetModelWithPropertiesForCache());

                distributedCache.SetString(DistributedCacheIds.SystemModels.ToString(), data, new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(600)
                });
            }

            var enumsCache = distributedCache.GetString(DistributedCacheIds.SystemEnums.ToString());
            if (enumsCache is null)
            {
                var data = JsonConvert.SerializeObject(await systemEnumService.EnumWithValueCollection());

                distributedCache.SetString(DistributedCacheIds.SystemEnums.ToString(), data, new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(600)
                });
            }

            await _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class SystemModelAndEnumCacheExtensions
    {
        public static IApplicationBuilder UseSystemModelAndEnumCache(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SystemModelAndEnumCache>();
        }
    }
}
