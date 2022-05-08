using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MES.Application.Web.Interfaces
{
    public interface IViewEngineService
    {
        public Task<string> RenderPartialToStringAsync(ControllerContext actionContext, ViewDataDictionary viewData, string viewPath, object model, ClaimsPrincipal user);
        public Task<string> RenderViewToStringAsync(ControllerContext actionContext, ViewDataDictionary viewData, string viewPath, object model, ClaimsPrincipal user);
    }
}
