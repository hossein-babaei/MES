using Helpers;
using MES.Application.Library.Enums;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Security.Claims;

namespace MES.Mvc.Filters
{
    public class ActivityTrackingFilter : IActionFilter
    {
        private readonly IDistributedCache _distributedCache;

        public ActivityTrackingFilter(IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var httpCtx = context.HttpContext;

            if (!httpCtx.Request.IsAjaxRequest())
            {
                string cacheString = _distributedCache.GetString(DistributedCacheIds.ActivityTracker.ToString());

                var routeValues = httpCtx.Request.RouteValues;
                string action = routeValues["action"].ToString();
                string controller = routeValues["controller"].ToString();
                string query = "";
                if (httpCtx.Request.QueryString.HasValue)
                    query = httpCtx.Request.QueryString.Value;

                string userId;
                if (context.HttpContext.User.Identity.IsAuthenticated)
                {
                    userId = httpCtx.User.FindFirstValue(ClaimTypes.NameIdentifier);
                }
                else
                {
                    if (httpCtx.Request.Cookies.ContainsKey("Activity"))
                        userId = httpCtx.Request.Cookies["Activity"];
                    else
                    {
                        userId = Guid.NewGuid().ToString();
                    }
                }
            }
        }
    }
}
