using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.StaticContents;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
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

        public async Task InvokeAsync(HttpContext httpContext, IDistributedCache distributedCache, ISystemTranslateService translateService)
        {
            var cache = distributedCache.Get(DistributedCacheIds.ClientSideTranslates.ToString());
            if (cache is null)
            {
                var keyList = ClientSideTranslateKeyList.Get();
                var data = JsonConvert.SerializeObject(await translateService.GetClientSideTranslates(keyList));
                
                distributedCache.SetString(DistributedCacheIds.ClientSideTranslates.ToString(), data, new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(600)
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
