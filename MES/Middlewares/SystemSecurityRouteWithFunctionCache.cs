using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace MES.Mvc.Middlewares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class SystemSecurityRouteWithFunctionCache
    {
        private readonly RequestDelegate _next;

        public SystemSecurityRouteWithFunctionCache(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext, IMemoryCache memoryCache, ISystemRouteService systemRoute)
        {
            string languageName = CultureInfo.CurrentCulture.Name;
            _ = await memoryCache.GetOrCreateAsync(MemoryCacheIds.SecurityRouteWithFunction.ToString() + languageName, async cacheEntry =>
            {
                cacheEntry.SlidingExpiration = TimeSpan.FromHours(2);
                return await systemRoute.SystemRouteWithFunction(languageName);
            });

            await _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class SystemSecurityRouteWithFunctionCacheExtensions
    {
        public static IApplicationBuilder UseSystemSecurityRouteWithFunctionCache(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SystemSecurityRouteWithFunctionCache>();
        }
    }
}
