using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Patterns;
using System.Threading.Tasks;

namespace Helpers
{
    public class AuthorizationRequirement : IAuthorizationRequirement { }

    public class PermissionHandler : AuthorizationHandler<AuthorizationRequirement>
    {
        //private readonly IHttpContextAccessor _httpContext;

        //public PermissionHandler(IHttpContextAccessor httpContext)
        //{
        //    _httpContext = httpContext;
        //}

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AuthorizationRequirement requirement)
        {
            if (context.Resource is HttpContext httpContext)
            {
                var endpoint = httpContext.GetEndpoint();
                var actionDescriptor = endpoint.Metadata.GetMetadata<ControllerActionDescriptor>();

                //var requiredValues = actionDescriptor.RequiredValues;

                //requiredValues.TryGetValue("controller", out var _controller);
                //requiredValues.TryGetValue("action", out var _action);

                //requiredValues.TryGetValue("page", out var _page);
                //requiredValues.TryGetValue("area", out var _area);

                //requiredValues.TryGetValue("id?", out var _id);

                //var query = _httpContext.HttpContext.Request.Query;

                //var isAuthenticated = context.User.Identity.IsAuthenticated;

                context.Succeed(requirement);

                //if (isAuthenticated && _controller != null && _action != null &&
                //    true) // handle permission for access to this route
                //{
                //     context.Succeed(requirement);
                //}
            }

            return Task.FromResult(0);
        }
    }
}
