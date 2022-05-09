using MES.Application.Library.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Threading.Tasks;

namespace MES.Application.Web.Interfaces
{
    public interface IViewEngineService
    {
        public Task<string> RenderPartialToStringAsync(ControllerContext actionContext, ViewDataDictionary viewData, string viewPath, object model, ViewEngineDataCacheLocation cacheLocation);
        public Task<string> RenderViewToStringAsync(ControllerContext actionContext, ViewDataDictionary viewData, string viewPath, object model, ViewEngineDataCacheLocation cacheLocation);
    }
}
