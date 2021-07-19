using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Threading.Tasks;

namespace Helpers
{
    public class AuthorizationRequirement : IAuthorizationRequirement { }

    public class PermissionHandler : AuthorizationHandler<AuthorizationRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AuthorizationRequirement requirement)
        {
            if (context.Resource is HttpContext httpContext)
            {
                var endpoint = httpContext.GetEndpoint();
                var actionDescriptor = endpoint.Metadata.GetMetadata<ControllerActionDescriptor>();

                string controller = actionDescriptor.ControllerName;
                string action = actionDescriptor.ActionName;
                var query = httpContext.Request.Query;

                bool isAuthenticated = context.User.Identity.IsAuthenticated;

                context.Succeed(requirement);

                //if (isAuthenticated && _controller != null && _action != null &&
                //    true) // handle permission for access to this route
                //{
                //     context.Succeed(requirement);
                //}
            }
            else if (context.Resource is AuthorizationFilterContext filterContext)
            {
                context.Succeed(requirement);
            }

            return Task.FromResult(0);
        }
    }
}
