using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Threading.Tasks;

namespace Helpers
{
    public class AuthorizationRequirement : IAuthorizationRequirement { }

    public class PermissionHandler : AuthorizationHandler<AuthorizationRequirement>
    {
        private readonly IHttpContextAccessor _httpContext;

        public PermissionHandler(IHttpContextAccessor httpContext)
        {
            _httpContext = httpContext;

        }

        protected async override Task HandleRequirementAsync(AuthorizationHandlerContext context, AuthorizationRequirement requirement)
        {


            if (context.Resource is RouteEndpoint endpoint)
            {
                endpoint.RoutePattern.RequiredValues.TryGetValue("controller", out var _controller);
                endpoint.RoutePattern.RequiredValues.TryGetValue("action", out var _action);

                endpoint.RoutePattern.RequiredValues.TryGetValue("page", out var _page);
                endpoint.RoutePattern.RequiredValues.TryGetValue("area", out var _area);

                endpoint.RoutePattern.RequiredValues.TryGetValue("id?", out var _id);

                var query = _httpContext.HttpContext.Request.Query;

                var isAuthenticated = context.User.Identity.IsAuthenticated;
                
                context.Succeed(requirement);

                //if (isAuthenticated && _controller != null && _action != null &&
                //    true) // handle permission for access to this route
                //{
                //     context.Succeed(requirement);
                //}
            }
        }
    }
}
