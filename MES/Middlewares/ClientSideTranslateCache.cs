using MES.Application.Interfaces.System;
using MES.Application.Library.StaticContents;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Threading.Tasks;

namespace MES.Mvc.Middlewares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class ClientSideTranslateCache
    {
        private readonly RequestDelegate _next;

        public ClientSideTranslateCache(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext, IMemoryCache memoryCache, ISystemTranslateService translateService)
        {
            var cache = memoryCache.Get("ClientSideTranslates");
            if (cache is null)
            {
                var keyList = ClientSideTranslateKeyList.Get();
                var data = await translateService.GetClientSideTranslates(keyList);
                memoryCache.Set("ClientSideTranslates", data, new MemoryCacheEntryOptions
                {
                    Priority = CacheItemPriority.High,
                    SlidingExpiration = TimeSpan.FromMinutes(30)
                });
            }

            await _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class ClientSideTranslateCacheExtensions
    {
        public static IApplicationBuilder UseClientSideTranslateCache(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ClientSideTranslateCache>();
        }
    }
}
