using MES.Application.Library.Enums;
using MES.Application.Web.Security.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES.Application.Web
{
    public class ViewEngineService
    {
        private readonly IRazorViewEngine _razorViewEngine;
        private readonly ITempDataProvider _tempDataProvider;
        private readonly IMemoryCache _memoryCache;

        public ViewEngineService(
            IRazorViewEngine razorViewEngine,
            ITempDataProvider tempDataProvider, 
            IMemoryCache memoryCache)
        {
            _razorViewEngine = razorViewEngine;
            _tempDataProvider = tempDataProvider;
            _memoryCache = memoryCache;
        }

        public async Task<string> RenderPartialToStringAsync(ControllerContext actionContext, ViewDataDictionary viewData, string viewPath, object model)
        {
            var viewEngineResult = _razorViewEngine.GetView(viewPath, viewPath, false);

            if (viewEngineResult.View == null || (!viewEngineResult.Success))
                throw new ArgumentNullException($"Unable to find view '{viewPath}'");

            viewData.Model = model;

            var view = viewEngineResult.View;
            var tempData = new TempDataDictionary(actionContext.HttpContext, _tempDataProvider);

            using var sw = new StringWriter();
            var viewContext = new ViewContext(actionContext, view, viewData, tempData, sw, new HtmlHelperOptions());
            await view.RenderAsync(viewContext);
            return sw.ToString();
        }

        public async Task<string> RenderViewToStringAsync(ControllerContext actionContext, ViewDataDictionary viewData, string viewPath, object model, string userName, ViewEngineType type)
        {
            var viewEngineResult = _razorViewEngine.GetView(viewPath, viewPath, false);

            if (viewEngineResult.View == null || (!viewEngineResult.Success))
                throw new ArgumentNullException($"Unable to find view '{viewPath}'");

            viewData.Model = model;

            var view = viewEngineResult.View;
            var tempData = new TempDataDictionary(actionContext.HttpContext, _tempDataProvider);

            using var sw = new StringWriter();
            var viewContext = new ViewContext(actionContext, view, viewData, tempData, sw, new HtmlHelperOptions());
            await view.RenderAsync(viewContext);
            string viewHtml = sw.ToString();
            var lines = viewHtml.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

            string modelName = viewData.ModelExplorer.ModelType.Name;
            var modelAccess = _memoryCache.Get<List<UserSecurityTreeModelModel>>($"{MemoryCacheIds.UserPermissionModels}-{userName}");

            var sb = new StringBuilder();
            if (type == ViewEngineType.Table)
            {
                var modelDetail = modelAccess.First(a => a.ModelName.Equals(modelName));
                switch (modelDetail.AccessType)
                {
                    case SystemPermissionTypes.Deny:
                        for (int i = 0; i < lines.Length; i++)
                        {
                            if (lines[i].Contains("table") && lines[i].Contains("sortable"))
                            {
                                while (!lines[i].Contains("</table>"))
                                    i++;

                                sb.AppendLine($"<div class=\"text-center p-5\"></div>");
                            }
                            sb.AppendLine(lines[i]);
                        }
                        break;
                    case SystemPermissionTypes.NotSet:
                        break;
                    default:
                        break;
                }
            }


            HandleViewSections(lines, out string scripts, out string links);

            using var sw2 = new StringWriter();
            var layout = _razorViewEngine.GetView("~/Views/Shared/_LayoutForRender.cshtml", "~/Views/Shared/_LayoutForRender.cshtml", true);
            var layoutView = layout.View;
            var layoutViewContext = new ViewContext(actionContext, layoutView, viewData, tempData, sw2, new HtmlHelperOptions());
            await layoutView.RenderAsync(layoutViewContext);
            string layoutHtml = sw2.ToString();

            if (!string.IsNullOrEmpty(scripts))
                layoutHtml = layoutHtml.Replace("[Scripts]", scripts);
            else
                layoutHtml = layoutHtml.Replace("[Scripts]", "");

            if (!string.IsNullOrEmpty(links))
                layoutHtml = layoutHtml.Replace("[Links]", links);
            else
                layoutHtml = layoutHtml.Replace("[Links]", "");

            layoutHtml = layoutHtml.Replace("[Body]", sb.ToString());

            return layoutHtml;
        }

        private static void HandleViewSections(string[] lines, out string scripts, out string links)
        {
            scripts = "";
            links = "";
            var sb = new StringBuilder();
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Contains("class=\"scripts\""))
                {
                    i++;
                    while (!lines[i].Contains("</div>"))
                    {
                        scripts += lines[i];
                        i++;
                    }
                    i++;
                }

                if (lines[i].Contains("class=\"links\""))
                {
                    i++;
                    while (!lines[i].Contains("</div>"))
                    {
                        links += lines[i];
                        i++;
                    }
                    i++;
                }

                sb.AppendLine(lines[i]);
            }
        }
    }
}