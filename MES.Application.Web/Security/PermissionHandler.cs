using MES.Application.Library.Enums;
using MES.Application.Web.Security.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Web.Security
{
    public class AuthorizationRequirement : IAuthorizationRequirement { }

    public class PermissionHandler : AuthorizationHandler<AuthorizationRequirement>
    {
        private readonly IMemoryCache _memoryCache;

        public PermissionHandler(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AuthorizationRequirement requirement)
        {
            if (context.Resource is HttpContext httpContext)
            {
                if (context.User.Identity.IsAuthenticated)
                {
                    if (context.User.Identity.Name == "admin@09101234567")
                    {
                        context.Succeed(requirement);
                        return Task.FromResult(0);
                    }

                    var endpoint = httpContext.GetEndpoint();
                    var actionDescriptor = endpoint.Metadata.GetMetadata<ControllerActionDescriptor>();
                    string controller = actionDescriptor.ControllerName;
                    string action = actionDescriptor.ActionName;
                    //IQueryCollection query = httpContext.Request.Query;
                    //string method = httpContext.Request.Method;

                    var permissionData = _memoryCache.Get<List<UserSecurityTreeModel>>($"{MemoryCacheIds.UserPermissionTree}-{context.User.Identity.Name}");

                    if (permissionData != null)
                    {
                        if (permissionData.Any(a => a.Action.Equals(action) && a.Controller.Equals(controller)))
                            context.Succeed(requirement);
                        else
                        {
                            //ToDo: The route must be checked to see if it is not successful in the route table
                            if (action.Contains("_Tree"))
                                if (permissionData.Any(a => a.AccessType == SystemPermissionTypes.Read && a.Controller.Equals(controller) && a.Action.Equals(action.Replace("_Tree", ""))))
                                    context.Succeed(requirement);


                            if (action.Contains("_Read"))
                                if (permissionData.Any(a => a.AccessType == SystemPermissionTypes.Read && a.Action.Equals(action.Replace("_Read", ""))))
                                    context.Succeed(requirement);
                        }
                    }
                }
            }
            else if (context.Resource is AuthorizationFilterContext filterContext)
            {
                context.Succeed(requirement);
            }

            return Task.FromResult(0);
        }
    }
}
