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

            using var stringWriter = new StringWriter();
            var viewContext = new ViewContext(actionContext, view, viewData, tempData, stringWriter, new HtmlHelperOptions());
            await view.RenderAsync(viewContext);
            return stringWriter.ToString();
        }

        public async Task<string> RenderViewToStringAsync(ControllerContext actionContext, ViewDataDictionary viewData, string viewPath, object model, string userName)
        {
            var viewEngineResult = _razorViewEngine.GetView(viewPath, viewPath, false);

            if (viewEngineResult.View == null || (!viewEngineResult.Success))
                throw new ArgumentNullException($"Unable to find view '{viewPath}'");

            viewData.Model = model;

            var view = viewEngineResult.View;
            var tempData = new TempDataDictionary(actionContext.HttpContext, _tempDataProvider);

            using var stringWriter = new StringWriter();
            var viewContext = new ViewContext(actionContext, view, viewData, tempData, stringWriter, new HtmlHelperOptions());
            await view.RenderAsync(viewContext);
            string viewHtml = stringWriter.ToString();
            var lines = viewHtml.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);


            var sb = new StringBuilder();
            var modelAccess = _memoryCache.Get<List<UserSecurityTreeModelModel>>($"{MemoryCacheIds.UserPermissionModels}-{userName}");

            List<PageModels> modelsInPage = new();
            bool modelFounded = false,
                excludeStringBuilder = false;
            ViewEngineType type = ViewEngineType.Table;
            UserSecurityTreeModelModel modelDetail = new();

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Contains("<table") && lines[i].Contains("sortable"))
                {
                    modelFounded = true;

                    int startIndex = lines[i].IndexOf("id=\"") + 4;
                    if (startIndex > -1)
                    {
                        int endIndex = lines[i].IndexOf("\"", startIndex);

                        modelDetail = modelAccess.First(a => a.ModelName.Equals(lines[i][startIndex..endIndex]));
                        type = ViewEngineType.Table;
                    }
                    else
                    {
                        while (startIndex <= 0)
                        {
                            sb.AppendLine(lines[i]);
                            i++;
                            startIndex = lines[i].IndexOf("id=\"");
                        }
                    }

                    sb.AppendLine(lines[i]);
                    continue;
                }

                if (lines[i].Contains("<form"))
                {
                    modelFounded = true;

                    int startIndex = lines[i].IndexOf("id=\"") + 4;
                    if (startIndex > -1)
                    {
                        int endIndex = lines[i].IndexOf("\"", startIndex);

                        modelDetail = modelAccess.First(a => a.ModelName.Equals(lines[i][startIndex..endIndex]));
                        type = ViewEngineType.Table;
                    }
                    else
                    {
                        while (startIndex <= 0)
                        {
                            sb.AppendLine(lines[i]);
                            i++;
                            startIndex = lines[i].IndexOf("id=\"");
                        }
                    }

                    sb.AppendLine(lines[i]);
                    continue;
                }

                if (modelFounded)
                {
                    if (modelDetail.AccessType == SystemPermissionTypes.Deny)
                    {
                        if (type == ViewEngineType.Table)
                        {
                            while (!lines[i].Contains("</table>"))
                                i++;

                            var noAccessResult = _razorViewEngine.GetView("~/Views/Shared/_NoAccessSection", "~/Views/Shared/_NoAccessSection", false);

                            using var denyStringWirter = new StringWriter();
                            await noAccessResult.View.RenderAsync(new ViewContext(actionContext, noAccessResult.View, viewData, tempData, denyStringWirter, new HtmlHelperOptions()));
                            sb.AppendLine(denyStringWirter.ToString());
                        }
                        else
                        {
                            while (!lines[i].Contains("</form>"))
                                i++;

                            var noAccessResult = _razorViewEngine.GetView("~/Views/Shared/_NoAccessSection", "~/Views/Shared/_NoAccessSection", false);

                            using var denyStringWirter = new StringWriter();
                            await noAccessResult.View.RenderAsync(new ViewContext(actionContext, noAccessResult.View, viewData, tempData, denyStringWirter, new HtmlHelperOptions()));
                            sb.AppendLine(denyStringWirter.ToString());
                        }

                        modelFounded = false;
                        modelDetail = new UserSecurityTreeModelModel();
                        continue;
                    }
                    else
                    {
                        if (type == ViewEngineType.Table)
                        {
                            if (lines[i].Contains("<th data-col"))
                            {
                                int startLine = i;
                                int startIndex = lines[i].IndexOf("<th data-col=");

                                int endIndex = lines[i].IndexOf("</th>");
                                if (endIndex <= 0)
                                    while (endIndex <= 0)
                                    {
                                        i++;
                                        endIndex = lines[i].IndexOf("</th>");
                                    }
                                int endLine = i;


                                string propertyName = lines[i][(startIndex + 14)..lines[i].IndexOf("\"", startIndex + 14)];
                                var propertyAccessType = modelDetail.UserSecurityTreeModelPropertyModels.Single(a => a.PropertyName.Equals(propertyName)).AccessType;

                                if (propertyAccessType == SystemPermissionTypes.Deny)
                                {
                                    if (startLine == endLine)
                                        lines[startLine] = lines[startLine].Remove(startIndex, (endIndex + 5) - startIndex);
                                    else
                                        lines[endIndex] = lines[endIndex].Remove(0, endIndex + 5);
                                }
                                else
                                {
                                    if (startLine == endLine)
                                    {
                                        string strToAppend = lines[startLine].Remove(endIndex + 5, lines[startLine].Length);
                                        strToAppend = strToAppend.Remove(0, startIndex);

                                        sb.AppendLine(strToAppend);

                                        lines[startLine] = lines[startLine].Remove(startIndex, (endIndex + 5) - startIndex);
                                    }
                                    else
                                    {
                                        for (int j = startLine; j < endLine; j++)
                                            sb.AppendLine(lines[j]);

                                        sb.AppendLine(lines[endIndex].Remove(0, endIndex + 5));

                                        lines[endIndex] = lines[endIndex].Remove(0, endIndex + 5);
                                    }
                                }

                                i--;
                                continue;
                            }
                            else if (lines[i].Contains("<td data-td"))
                            {
                                int startLine = i;
                                int startIndex = lines[i].IndexOf("<td data-td=");

                                int endIndex = lines[i].IndexOf("</td>");
                                if (endIndex <= 0)
                                    while (endIndex <= 0)
                                    {
                                        i++;
                                        endIndex = lines[i].IndexOf("</td>");
                                    }
                                int endLine = i;


                                string propertyName = lines[i][(startIndex + 13)..lines[i].IndexOf("\"", startIndex + 13)];
                                var propertyAccessType = modelDetail.UserSecurityTreeModelPropertyModels.Single(a => a.PropertyName.Equals(propertyName)).AccessType;

                                if (propertyAccessType == SystemPermissionTypes.Deny)
                                {
                                    if (startLine == endLine)
                                        lines[startLine] = lines[startLine].Remove(startIndex, (endIndex + 5) - startIndex);
                                    else
                                        lines[endIndex] = lines[endIndex].Remove(0, endIndex + 5);

                                    i--;
                                }
                                continue;
                            }
                        }
                        else
                        {
                            if (lines[i].Contains("<input") || lines[i].Contains("<select"))
                            {

                            }
                        }
                    }

                    if (type == ViewEngineType.Table && lines[i].Contains("</table>"))
                        modelFounded = false;
                    else if (type == ViewEngineType.Form && lines[i].Contains("</form>"))
                        modelFounded = false;
                }


                if (!excludeStringBuilder)
                    sb.AppendLine(lines[i]);

                excludeStringBuilder = false;
            }


            HandleViewSections(lines, out string scripts, out string links);

            using var layoutStringWriter = new StringWriter();
            var layout = _razorViewEngine.GetView("~/Views/Shared/_LayoutForRender.cshtml", "~/Views/Shared/_LayoutForRender.cshtml", true);
            var layoutView = layout.View;
            var layoutViewContext = new ViewContext(actionContext, layoutView, viewData, tempData, layoutStringWriter, new HtmlHelperOptions());
            await layoutView.RenderAsync(layoutViewContext);
            string layoutHtml = layoutStringWriter.ToString();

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

        class PageModels
        {
            public string ModelName { get; set; }
            public ViewEngineType Type { get; set; }
        }

        class ModelPropertyLocations
        {
            public int StartLine { get; set; }
            public int StartIndex { get; set; }
            public int EndLine { get; set; }
            public int EndIndex { get; set; }
            public string PropertyName { get; set; }
        }
    }
}