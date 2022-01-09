using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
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

        public Task Invoke(HttpContext httpContext, IMemoryCache memoryCache)
        {

            return _next(httpContext);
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
