using MES.Infra.Data.Context;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Middlewares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class UserFullnameSession
    {
        private readonly RequestDelegate _next;

        public UserFullnameSession(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext, ApplicationDbContext _context)
        {
            if (httpContext.Session != null)
            {
                var u = httpContext.User;
                if (u.Identity.IsAuthenticated)
                {
                    string userName = httpContext.User.Identity.Name;
                    if (httpContext.Session.GetString("Name") == null || httpContext.Session.GetString("Avatar") == null)
                    {
                        var x = await _context.ApplicationUser.AsNoTracking().SingleOrDefaultAsync(a => a.UserName.Equals(userName));
                        httpContext.Session.SetString("Name", $"{x.Firstname} {x.Lastname}");
                        httpContext.Session.SetString("Avatar", string.IsNullOrEmpty(x.Avatar) ? "" : x.Avatar);
                    }
                }
                else
                {
                    if (httpContext.Session.Get("Name") != null)
                        httpContext.Session.Remove("Name");

                    if (httpContext.Session.Get("Avatar") != null)
                        httpContext.Session.Remove("Avatar");
                }
            }

            await _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class UserFullnameSessionExtensions
    {
        public static IApplicationBuilder UseUserFullnameSession(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<UserFullnameSession>();
        }
    }
}
