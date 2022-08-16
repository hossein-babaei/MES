using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using MES.Application.Web.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
    public class ViewEngineService : IViewEngineService
    {
        private readonly IRazorViewEngine _razorViewEngine;
        private readonly ITempDataProvider _tempDataProvider;
        private readonly IMemoryCache _memoryCache;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ViewEngineService(
            IRazorViewEngine razorViewEngine,
            ITempDataProvider tempDataProvider,
            IMemoryCache memoryCache,
            IHttpContextAccessor httpContextAccessor)
        {
            _razorViewEngine = razorViewEngine;
            _tempDataProvider = tempDataProvider;
            _memoryCache = memoryCache;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<string> RenderPartialToStringAsync(ControllerContext actionContext, ViewDataDictionary viewData, string viewPath, object model, ViewEngineDataCacheLocation cacheLocation)
        {
            string userName = _httpContextAccessor.HttpContext.User.Identity.Name;

            var viewEngineResult = _razorViewEngine.GetView(viewPath, viewPath, false);

            if (viewEngineResult.View == null || (!viewEngineResult.Success))
                throw new ArgumentNullException($"Unable to find view '{viewPath}'");

            viewData.Model = model;

            SetFormCache(viewData, cacheLocation, userName);

            var view = viewEngineResult.View;
            var tempData = new TempDataDictionary(actionContext.HttpContext, _tempDataProvider);

            using var stringWriter = new StringWriter();
            var viewContext = new ViewContext(actionContext, view, viewData, tempData, stringWriter, new HtmlHelperOptions());
            await view.RenderAsync(viewContext);
            string html = stringWriter.ToString();

            var lines = html.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

            var (Result, DataChangeKey) = await HandleModelPermissions(actionContext, viewData, tempData, lines, cacheLocation, userName);

            if (Result.IndexOf("<div class=\"modal-body\">") > -1)
                return Result.Insert(Result.IndexOf("<div class=\"modal-body\">") + 24,
                    $"<input type=\"hidden\" value=\"{DataChangeKey}\" id=\"DataChangeKey\" />");
            else
                return Result;
        }

        public async Task<string> RenderViewToStringAsync(ControllerContext actionContext, ViewDataDictionary viewData, string viewPath, object model, ViewEngineDataCacheLocation cacheLocation)
        {
            string userName = _httpContextAccessor.HttpContext.User.Identity.Name;
            var viewEngineResult = _razorViewEngine.GetView(viewPath, viewPath, false);

            if (viewEngineResult.View == null || (!viewEngineResult.Success))
                throw new ArgumentNullException($"Unable to find view '{viewPath}'");

            viewData.Model = model;

            SetFormCache(viewData, cacheLocation, userName);

            var view = viewEngineResult.View;
            var tempData = new TempDataDictionary(actionContext.HttpContext, _tempDataProvider);

            using var stringWriter = new StringWriter();
            var viewContext = new ViewContext(actionContext, view, viewData, tempData, stringWriter, new HtmlHelperOptions());
            await view.RenderAsync(viewContext);
            string viewHtml = stringWriter.ToString();

            var lines = viewHtml.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

            //excluding Template controller
            if (!viewPath.Contains("Template"))
            {
                var (Result, DataChangeKey) = await HandleModelPermissions(actionContext, viewData, tempData, lines, cacheLocation, userName);
                viewHtml = Result;
            }
            var body = viewHtml;

            HandleViewSections(lines, out string scripts, out string links);

            using var layoutStringWriter = new StringWriter();
            var layout = _razorViewEngine.GetView("~/Views/Shared/_LayoutForRender.cshtml", "~/Views/Shared/_LayoutForRender.cshtml", true);
            var layoutView = layout.View;
            var layoutViewContext = new ViewContext(actionContext, layoutView, viewData, tempData, layoutStringWriter, new HtmlHelperOptions());
            await layoutView.RenderAsync(layoutViewContext);
            string layoutHtml = layoutStringWriter.ToString();

            if (!string.IsNullOrEmpty(scripts))
            {
                //removing scripts div from body
                int startIndex = body.IndexOf("<div class=\"scripts\">");
                body = body.Remove(startIndex, (body.IndexOf("</div>", startIndex) + 6) - startIndex);

                layoutHtml = layoutHtml.Replace("[Scripts]", scripts);
            }
            else
                layoutHtml = layoutHtml.Replace("[Scripts]", "");

            if (!string.IsNullOrEmpty(links))
            {
                //removing links div from body
                int startIndex = body.IndexOf("<div class=\"links\">");
                body = body.Remove(startIndex, (body.IndexOf("</div>", startIndex) + 6) - startIndex);

                layoutHtml = layoutHtml.Replace("[Links]", links);
            }
            else
                layoutHtml = layoutHtml.Replace("[Links]", "");

            layoutHtml = layoutHtml.Replace("[Body]", body);

            return layoutHtml;
        }

        private void SetFormCache(ViewDataDictionary viewData, ViewEngineDataCacheLocation cacheLocation, string userName)
        {
            if (cacheLocation != ViewEngineDataCacheLocation.None)
            {
                if (cacheLocation == ViewEngineDataCacheLocation.Model)
                {
                    dynamic dynamicData = (dynamic)viewData.Model;

                    if (viewData.Model.GetType().GetProperty("Id") == null)
                        _memoryCache.Set($"{userName}-{viewData.Model.GetType().Name}-{dynamicData.RowId}", viewData.Model);
                    else
                        _memoryCache.Set($"{userName}-{viewData.Model.GetType().Name}-{dynamicData.Id}", viewData.Model);

                }
                else
                {
                    if (viewData.Keys.Contains("Data"))
                    {
                        var keysArray = viewData.Keys.ToArray();
                        var valuesArray = viewData.Values.ToArray();
                        int indexOfData = 0;

                        for (int i = 0; i < viewData.Keys.Count; i++)
                            if (keysArray[i] == "Data")
                                indexOfData = i;

                        var data = valuesArray[indexOfData];

                        dynamic dynamicData = (dynamic)data;

                        if (data.GetType().GetProperty("Id") == null)
                            _memoryCache.Set($"{userName}-{data.GetType().Name}-{dynamicData.RowId}", data);
                        else
                            _memoryCache.Set($"{userName}-{data.GetType().Name}-{dynamicData.Id}", data);
                    }
                }
            }
        }

        private async Task<(string Result, string DataChangeKey)> HandleModelPermissions(ControllerContext actionContext, ViewDataDictionary viewData, TempDataDictionary tempData, string[] lines, ViewEngineDataCacheLocation cacheLocation, string userName)
        {
            var sb = new StringBuilder();
            var sectionStringBuilder = new StringBuilder();
            var modelAccess = _memoryCache.Get<List<UserSecurityTreeModelModel>>($"{MemoryCacheIds.UserPermissionModels}-{userName}");

            int startIndex = -1, startLine = 0, endIndex = -1, endLine = 0, firstOpeningContainerLine = 0, firstOpeningContainerIndex = 0, openingContainerCounter = 0, closingContainerCounter = 0;
            string propName = "", containerTagType = "", modelName = "", dataChangeKey = "";
            bool modelFounded = false, excludeStringBuilder = false, formSectionDenied = false;

            List<(int lineNo, int sbLineNo, int lineNoIndex)> removeStringBuilderList = new();


            ViewEngineType type = ViewEngineType.Table;
            UserSecurityTreeModelModel modelDetail = new();

            for (int i = 0; i < lines.Length; i++)
            {
                startLine = i;
                endLine = i;

                if (lines[i].Contains("<table") && lines[i].Contains("sortable"))
                {
                    modelFounded = true;

                    startIndex = lines[i].IndexOf("id=\"");
                    if (startIndex == -1)
                        while (startIndex <= 0)
                        {

                            sb.AppendLine(lines[i]);
                            i++;
                            startIndex = lines[i].IndexOf("id=\"");
                        }

                    startIndex += 4;
                    endIndex = lines[i].IndexOf("\"", startIndex);
                    modelDetail = modelAccess.FirstOrDefault(a => a.ModelName.Equals(lines[i][startIndex..endIndex]));
                    if (modelDetail is null)
                        modelFounded = false;

                    type = ViewEngineType.Table;

                    if (modelDetail is not null)
                    {


                        sb.AppendLine(lines[i]);
                        continue;
                    }
                    else
                        modelFounded = false;
                }

                if (lines[i].Contains("<form data-model"))
                {
                    modelFounded = true;

                    startIndex = lines[i].IndexOf("data-model=\"");
                    if (startIndex == -1)
                        while (startIndex <= 0)
                        {
                            sb.AppendLine(lines[i]);
                            i++;
                            startIndex = lines[i].IndexOf("id=\"");
                        }

                    startIndex += 12;
                    endIndex = lines[i].IndexOf("\"", startIndex);
                    modelName = lines[i][startIndex..endIndex];
                    modelDetail = modelAccess.FirstOrDefault(a => a.ModelName.Equals(modelName));
                    if (modelDetail is null)
                        modelFounded = false;

                    type = ViewEngineType.Form;

                    if (modelDetail is not null)
                    {
                        sb.AppendLine(lines[i]);
                        continue;
                    }
                    else
                        modelFounded = false;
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
                                startLine = i;
                                startIndex = lines[i].IndexOf("<th data-col=");

                                endIndex = lines[i].IndexOf("</th>");
                                if (endIndex <= 0)
                                    while (endIndex <= 0)
                                    {
                                        i++;
                                        endIndex = lines[i].IndexOf("</th>");
                                    }
                                endLine = i;


                                propName = lines[i][(startIndex + 14)..lines[i].IndexOf("\"", startIndex + 14)];
                                var propertyAccessType = modelDetail.UserSecurityTreeModelPropertyModels.SingleOrDefault(a => a.PropertyName.Equals(propName))?.AccessType;
                                if (propertyAccessType.HasValue)
                                {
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
                                            string strToAppend = lines[startLine];

                                            if (endIndex + 5 != lines[startLine].Length)
                                                strToAppend = strToAppend.Remove(endIndex + 5, lines[startLine].Length - 1);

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
                            }
                            else if (lines[i].Contains("<td data-td"))
                            {
                                startLine = i;
                                startIndex = lines[i].IndexOf("<td data-td=");

                                propName = lines[i][(startIndex + 13)..lines[i].IndexOf("\"", startIndex + 13)];
                                var propertyAccessType = modelDetail.UserSecurityTreeModelPropertyModels.Single(a => a.PropertyName.Equals(propName)).AccessType;

                                endIndex = lines[i].IndexOf("</td>");
                                if (endIndex <= 0)
                                    while (endIndex <= 0)
                                    {
                                        i++;
                                        endIndex = lines[i].IndexOf("</td>");
                                    }
                                endLine = i;


                                if (propertyAccessType == SystemPermissionTypes.Deny)
                                {
                                    if (startLine == endLine)
                                        lines[startLine] = lines[startLine].Remove(startIndex, (endIndex + 5) - startIndex);
                                    else
                                        lines[endLine] = lines[endLine].Remove(0, endIndex + 5);

                                    i--;
                                    continue;
                                }

                                for (int j = startLine; j <= endLine; j++)
                                    sb.AppendLine(lines[j]);

                                continue;
                            }
                        }
                        else
                        {
                            if (lines[i].Contains("form-group"))
                            {
                                int indexOfFormGroup = lines[i].IndexOf("form-group");

                                firstOpeningContainerLine = i;
                                firstOpeningContainerIndex = lines[i][0..indexOfFormGroup].LastIndexOf('<');
                                containerTagType = lines[i][(firstOpeningContainerIndex + 1)..lines[i].IndexOf(" ", firstOpeningContainerIndex)];
                                openingContainerCounter = 1;
                            }

                            if (i != firstOpeningContainerLine && firstOpeningContainerLine > 0 && lines[i].Contains($"<{containerTagType}"))
                                openingContainerCounter++;

                            if (firstOpeningContainerLine > 0 && lines[i].Contains($"</{containerTagType}"))
                            {
                                closingContainerCounter++;
                                if (closingContainerCounter == openingContainerCounter)
                                {
                                    if (!formSectionDenied)
                                    {
                                        sectionStringBuilder.AppendLine(lines[i][0..(lines[i].IndexOf($"</{containerTagType}") + containerTagType.Length + 3)]);
                                        sb.AppendLine(sectionStringBuilder.ToString());
                                        formSectionDenied = false;
                                    }

                                    lines[i] = lines[i].Remove(0, lines[i].IndexOf($"</{containerTagType}") + containerTagType.Length + 3);

                                    sectionStringBuilder.Clear();
                                    firstOpeningContainerLine = 0;
                                    firstOpeningContainerIndex = 0;
                                    openingContainerCounter = 0;
                                    closingContainerCounter = 0;
                                    containerTagType = "";

                                    if (!string.IsNullOrWhiteSpace(lines[i].Trim()))
                                    {
                                        i--;
                                        continue;
                                    }
                                }
                            }

                            if (lines[i].Contains("<input") || lines[i].Contains("<select"))
                            {
                                if (lines[i].Contains("view-engine-skip"))
                                {
                                    startIndex = lines[i].IndexOf("<input");

                                    endIndex = lines[i].IndexOf(">");
                                    while(endIndex == -1)
                                    {
                                        i++;
                                        endIndex = lines[i].IndexOf(">");
                                        endLine = i;
                                    }

                                    if (i == startLine)
                                    {
                                        string strToAppend = lines[startLine];

                                        strToAppend = strToAppend.Remove(0, startIndex);
                                        if (endIndex + 1 != lines[startLine].Length)
                                            strToAppend = lines[startLine].Remove(endIndex + 1, lines[startLine].Length);
                                        sectionStringBuilder.AppendLine(strToAppend);

                                        lines[startLine] = lines[startLine].Remove(startIndex, (endIndex + 1) - startIndex);
                                    }
                                    else
                                    {
                                        for (int j = startLine; j < endLine; j++)
                                            sectionStringBuilder.AppendLine(lines[j]);

                                        if (endIndex + 1 != lines[endLine].Length)
                                            sectionStringBuilder.AppendLine(lines[endLine].Remove(endIndex, lines[endLine].Length));
                                        else
                                            sectionStringBuilder.AppendLine(lines[endLine]);

                                        lines[endLine] = lines[endLine].Remove(0, endIndex + 1);
                                    }

                                    i--;
                                    continue;
                                }

                                if (lines[i].Contains("<input") && !lines[i].Contains("__RequestVerificationToken"))
                                {
                                    if (lines[i].Contains("name=\"Id\""))
                                    {
                                        int indexOfValue = lines[i].IndexOf("value=");
                                        dataChangeKey = $"{modelName}-{lines[i][(indexOfValue + 7)..lines[i].IndexOf('"', indexOfValue + 7)]}";
                                    }

                                    startIndex = lines[i].IndexOf("<input");

                                    endIndex = lines[i].IndexOf(">");
                                    while (!lines[i].Contains("id="))
                                        i++;

                                    // this condition is for skip inputs that has no id
                                    if (endIndex > -1 && i > startLine)
                                    {
                                        string strToAppend = lines[startLine];
                                        if (endIndex + 1 != lines[startLine].Length)
                                            strToAppend = lines[startLine].Remove(endIndex + 1, lines[startLine].Length);

                                        strToAppend = strToAppend.Remove(0, startIndex);
                                        sectionStringBuilder.AppendLine(strToAppend);

                                        lines[startLine] = lines[startLine].Remove(startIndex, (endIndex + 1) - startIndex);

                                        i = startLine;
                                        continue;
                                    }

                                    propName = lines[i][(lines[i].IndexOf("id=") + 4)..lines[i].IndexOf("\"", lines[i].IndexOf("id=") + 4)];
                                    i = startLine;

                                    if (endIndex <= 0)
                                        while (endIndex <= -1)
                                        {
                                            i++;
                                            endIndex = lines[i].IndexOf(">");
                                        }
                                    endLine = i;

                                    var propertyAccessType = modelDetail.UserSecurityTreeModelPropertyModels.Single(a => a.PropertyName.Equals(propName)).AccessType;
                                    if (propertyAccessType == SystemPermissionTypes.Deny)
                                    {
                                        if (startLine == endLine)
                                            lines[startLine] = lines[startLine].Remove(startIndex, (endIndex + 1) - startIndex);
                                        else
                                            lines[endIndex] = lines[endIndex].Remove(0, endIndex + 1);

                                        formSectionDenied = true;
                                    }
                                    else
                                    {
                                        string attr = "";
                                        if (propertyAccessType == SystemPermissionTypes.Read)
                                            attr = " readonly ";

                                        if (startLine == endLine)
                                        {
                                            string strToAppend = lines[startLine];
                                            if (endIndex + 1 != lines[startLine].Length)
                                                strToAppend = lines[startLine].Remove(endIndex + 1, lines[startLine].Length);

                                            strToAppend = strToAppend.Remove(0, startIndex);
                                            strToAppend = strToAppend[0..strToAppend.IndexOf("id=")] + attr + strToAppend[strToAppend.IndexOf("id=")..strToAppend.Length];
                                            sectionStringBuilder.AppendLine(strToAppend);

                                            lines[startLine] = lines[startLine].Remove(startIndex, (endIndex + 1) - startIndex);
                                        }
                                        else
                                        {
                                            for (int j = startLine; j < endLine; j++)
                                            {
                                                if (j == startLine)
                                                    sectionStringBuilder.AppendLine(lines[j][0..7] + attr + lines[j][7..(lines[j].Length - 1)]);
                                                else
                                                    sectionStringBuilder.AppendLine(lines[j]);
                                            }
                                            sectionStringBuilder.AppendLine(lines[endIndex].Remove(0, endIndex + 1));

                                            lines[endIndex] = lines[endIndex].Remove(0, endIndex + 1);
                                        }
                                    }
                                    i--;
                                    continue;
                                }
                                else if (lines[i].Contains("<select"))
                                {
                                    startIndex = lines[i].IndexOf("<select");

                                    endIndex = lines[i].IndexOf("</select>");
                                    while (!lines[i].Contains("id="))
                                        i++;

                                    //Avoid confusing data-id with id
                                    while (lines[i].IndexOf("data-id=") > -1)
                                    {
                                        int indexOfDataDashId = lines[i].IndexOf("data-id=");
                                        lines[i] = lines[i].Remove(indexOfDataDashId, (lines[i].IndexOf("\"", indexOfDataDashId + 9) - indexOfDataDashId) + 1);
                                    }
                                    //

                                    propName = lines[i][(lines[i].IndexOf("id=") + 4)..lines[i].IndexOf("\"", lines[i].IndexOf("id=") + 4)];
                                    i = startLine;

                                    if (endIndex <= 0)
                                        while (endIndex <= -1)
                                        {
                                            i++;
                                            endIndex = lines[i].IndexOf("</select>");
                                        }
                                    endLine = i;

                                    var propertyAccessType = modelDetail.UserSecurityTreeModelPropertyModels.Single(a => a.PropertyName.Equals(propName)).AccessType;
                                    if (propertyAccessType == SystemPermissionTypes.Deny)
                                    {
                                        if (startLine == endLine)
                                            lines[startLine] = lines[startLine].Remove(startIndex, (endIndex + 9) - startIndex);
                                        else
                                            lines[endIndex] = lines[endIndex].Remove(0, endIndex + 9);

                                        formSectionDenied = true;
                                    }
                                    else
                                    {
                                        string attr = "";
                                        if (propertyAccessType == SystemPermissionTypes.Read)
                                            attr = " readonly ";

                                        if (startLine == endLine)
                                        {

                                            string strToAppend = lines[startLine];
                                            if (endIndex + 9 != lines[startLine].Length)
                                                strToAppend = lines[startLine].Remove(endIndex + 9, lines[startLine].Length);

                                            strToAppend = strToAppend.Remove(0, startIndex);
                                            strToAppend = strToAppend[0..strToAppend.IndexOf("id=")] + attr + strToAppend[strToAppend.IndexOf("id=")..strToAppend.Length];

                                            sectionStringBuilder.AppendLine(strToAppend);

                                            lines[startLine] = lines[startLine].Remove(startIndex, (endIndex + 9) - startIndex);
                                        }
                                        else
                                        {
                                            for (int j = startLine; j < endLine; j++)
                                                if (j == startLine)
                                                    sectionStringBuilder.AppendLine(lines[j][startIndex..(startIndex + 8)] + attr + lines[j][(startIndex + 8)..lines[j].Length]);
                                                else
                                                    sectionStringBuilder.AppendLine(lines[j]);

                                            sectionStringBuilder.AppendLine(lines[endLine].Remove(endIndex + 9, lines[endLine].Length - (endIndex + 9)));

                                            lines[endLine] = lines[endLine].Remove(0, endIndex + 9);
                                        }
                                    }
                                    i--;
                                    continue;
                                }
                            }

                            if (firstOpeningContainerLine > 0)
                            {
                                if (!string.IsNullOrWhiteSpace(lines[i].Trim()))
                                    sectionStringBuilder.AppendLine(lines[i]);

                                continue;
                            }

                            //for hidden inputs that not have form-group
                            if (firstOpeningContainerLine == 0 && sectionStringBuilder.Length > 0)
                            {
                                sb.AppendLine(sectionStringBuilder.ToString());
                                sectionStringBuilder.Clear();
                            }
                        }
                    }

                    if (type == ViewEngineType.Table && lines[i].Contains("</table>"))
                        modelFounded = false;
                    else if (type == ViewEngineType.Form && lines[i].Contains("</form>"))
                        modelFounded = false;
                }


                if (!excludeStringBuilder && !string.IsNullOrWhiteSpace(lines[i].Trim()))
                    sb.AppendLine(lines[i]);

                excludeStringBuilder = false;
            }



            return new(sb.ToString(), dataChangeKey);
        }

        private static void HandleViewSections(string[] lines, out string scripts, out string links)
        {
            scripts = "";
            links = "";
            var stringBuilder = new StringBuilder();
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

                stringBuilder.AppendLine(lines[i]);
            }
        }
    }
}