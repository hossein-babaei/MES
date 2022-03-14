using MES.Infra.Data.Context;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Quartz;
using System.Threading.Tasks;

namespace Middlewares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class SchedulerRunner
    {
        private readonly RequestDelegate _next;

        public SchedulerRunner(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext, ISchedulerFactory scheduler, ApplicationDbContext db)
        {

            await MES.Domain.Scheduler.Execute.Run(scheduler, db);
            //await db.SaveChangesAsync();
            await _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class SchedulerRunnerExtensions
    {
        public static IApplicationBuilder SchedulerRunner(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SchedulerRunner>();
        }
    }
}
