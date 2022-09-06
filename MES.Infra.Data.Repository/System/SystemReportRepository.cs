using MES.Application.Library.Enums;
using MES.Application.Library.Extender;
using MES.Application.Library.Helpers;
using MES.Application.Library.PresentationNotifier;
using MES.Application.Library.WhereClauseBuilder;
using MES.Application.Library.WhereClauseBuilder.Models;
using MES.Domain.DirectCommands.System.SystemReport;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using MES.Infra.Data.Base;
using sys = System;
using System.Collections.Generic;
using System.Reflection;
using MES.Application.Library.LuckySheet;
using MES.Application.Library.Models;
using MES.Application.Library.Attributes;
using ClosedXML.Excel;
using System.Globalization;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Data.Common;

namespace MES.Infra.Data.Repository.System
{
    public class SystemReportRepository : Repository<SystemReport>, ISystemReportRepository
    {
        private readonly ILuckySheetService _luckySheetService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWhereClauseBuilderService _whereClauseBuilderService;

        public SystemReportRepository(DbFactory dbFactory, ILuckySheetService luckySheetService, IHttpContextAccessor httpContextAccessor, IWhereClauseBuilderService whereClauseBuilderService) : base(dbFactory)
        {
            _validation = Validation;
            _luckySheetService = luckySheetService;
            _httpContextAccessor = httpContextAccessor;
            _whereClauseBuilderService = whereClauseBuilderService;
        }

        public async Task<(string SheetData, byte[] SheetBytes)> ProcessViewerDatasheetPostRequest(string connectionString, string queryString, string reportTitle, SystemReportDataType reportDataType, string storedProcedureName, List<(string FilterColumn, ReportFilterOperator FilterOperator, string Value)> filters, List<MakeWhereInputModel> whereCluaseList)
        {
            var whereCluase = _whereClauseBuilderService.MakeWhereCondition(whereCluaseList);

            if (reportDataType == SystemReportDataType.StoredProcedures)
            {
                var spDetail = await _dbFactory.DbContext.StoredProcedureDetail
                   .FromSqlRaw($"Select replace(p.name,'@','') as ParameterName, t.name as ParameterType from sys.parameters p join sys.types t on p.system_type_id = t.system_type_id and p.user_type_id = t.user_type_id Where p.object_id in (Select procedures.object_id From sys.procedures where name not like 'sp_%' and procedures.name = '{storedProcedureName}')")
                   .ToListAsync();

                whereCluase = whereCluase.Replace("And", ",").Replace("LIKE", "=").Replace("%", "").Replace(">", "=").Replace(">=", "=").Replace("<", "=").Replace("<=", "=");
                foreach (var item in spDetail)
                    whereCluase = whereCluase.Replace(item.ParameterName, $"@{item.ParameterName}");

                queryString = $"exec {storedProcedureName} {whereCluase}";
            }

            SqlDataAccess sqlDataAccess = new(connectionString);
            var columns = sqlDataAccess.GetTableColumns(queryString);

            //if (reportDataType == SystemReportDataType.Query)
            //    columns = sqlDataAccess.GetTableColumns(queryString);
            //else if (reportDataType == SystemReportDataType.StoredProcedures)
            //{
            //    columns = sqlDataAccess.GetTableColumns(queryString);
            //    var spDetail = await _dbFactory.DbContext.StoredProcedureDetail
            //        .FromSqlRaw($"Select replace(p.name,'@','') as ParameterName, t.name as ParameterType from sys.parameters p join sys.types t on p.system_type_id = t.system_type_id and p.user_type_id = t.user_type_id Where p.object_id in (Select procedures.object_id From sys.procedures where name not like 'sp_%' and procedures.name = '{storedProcedureName}')")
            //        .ToListAsync();

            //    foreach (var item in spDetail)
            //        columns.Add((item.ParameterName, SqlServerDataTypeMapper.MapType(item.ParameterType)));
            //}

            if (columns.Any(a => a.ColumnName.Equals("RowVersion")))
                columns.Remove(columns.SingleOrDefault(a => a.ColumnName.Equals("RowVersion")));

            List<string> numbers = new() { "Int64", "Int32", "Int16", "Byte", "Double", "Decimal" };
            var typeExtender = new TypeExtender("ProcessReportOutputCommand", typeof(ProcessReportOutputCommand));
            int initialColumnsLength = columns.Count;
            List<int> skippedIndexList = new();
            for (int i = 0; i < initialColumnsLength; i++)
            {
                if (columns[i].ColumnName == "RowId" || columns[i].ColumnName == "RowVersion")
                    skippedIndexList.Add(i);
                else
                {
                    if (numbers.Contains(columns[i].ColumnType.Name))
                        typeExtender.AddProperty(columns[i].ColumnName, columns[i].ColumnType, typeof(SheetMaxDataSizeAttribute), new object[] { 50 });
                    else
                        typeExtender.AddProperty(columns[i].ColumnName, columns[i].ColumnType, typeof(SheetMaxDataSizeAttribute), new object[] { 200 });
                }
            }

            var returnedClass = typeExtender.FetchType();
            PropertyInfo[] props = returnedClass.GetProperties();
            List<dynamic> data = new();
            DbDataReader dataReader;
            var sql = new SqlDataAccess(connectionString);

            if (reportDataType == SystemReportDataType.Query)
                dataReader = sql.GetDataReader($"{queryString} Where {whereCluase}", null, sys.Data.CommandType.Text);
            else
                dataReader = sql.GetDataReader(queryString, null, sys.Data.CommandType.Text);

            while (dataReader.Read())
            {
                var obj = Activator.CreateInstance(returnedClass);


                for (int i = 0; i < props.Length; i++)
                    if (!skippedIndexList.Contains(i))
                        if (dataReader[i].GetType().Name != "DBNull")
                            props[i].SetValue(obj, dataReader[i]);


                data.Add(obj);
            }
            //var data = _dbFactory.DbContext.SqlQuery<ProcessReportOutputCommand>(obj, $"{queryString} Where {whereCluase}");
            var sheetData = _luckySheetService.MakeSheetData(returnedClass, data, new MakeSheetDataInputModel
            {
                SheetName = reportTitle,
                Index = 0,
                Order = 0
            });

            //creating excel file
            string docTitle = reportTitle;

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add(reportTitle);
            bool isRtl = CultureInfo.CurrentCulture.TextInfo.IsRightToLeft;
            ws.RightToLeft = isRtl;

            var columnsTranslateKeys = new List<string>();
            foreach (var filter in filters)
                columnsTranslateKeys.Add($"{reportTitle}**{filter.FilterColumn}");
            var requiredTranslateKeys = new List<string>() { "Creator Username", "Report Create Date", "Report Filters", "Report Data" };

            var requiredTranslates = await _dbFactory.DbContext.SystemTranslate.AsNoTracking()
                .Where(a => (requiredTranslateKeys.Contains(a.Key) && a.Type == SystemTranslateTypes.ViewsAndContents) &&
                (columnsTranslateKeys.Contains(a.Key) && a.Type == SystemTranslateTypes.DataAnnotations) &&
                a.LanguageId.Equals(_dbFactory.DbContext.SystemLanguage.AsNoTracking().Where(b => b.Name.Equals(CultureInfo.CurrentCulture.Name))
                .Select(b => b.Id).Single())).Select(a => new { a.Key, a.Value }).ToListAsync();

            //row 1
            ws.Cell(1, 1).Value = docTitle;

            var rngTable = ws.Range(ws.Cell(1, 1), ws.Cell(1, columns.Count));
            rngTable.FirstRow().Merge();

            rngTable.FirstRow().Style
                .Font.SetBold()
                .Font.SetFontSize(15)
                    .Fill.SetBackgroundColor(XLColor.LightGray);
            //
            //row 2
            ws.Cell(2, 1).Value = $"{requiredTranslates.Where(a => a.Key.Equals("Creator Username")).Select(a => a.Value).SingleOrDefault() ?? "Creator Username"}: {_httpContextAccessor.HttpContext.User.Identity.Name}";

            var rngTable2 = ws.Range(ws.Cell(2, 1), ws.Cell(2, columns.Count));
            rngTable2.FirstRow().Merge();

            rngTable2.FirstRow().Style
                .Font.SetItalic()
                .Font.SetUnderline()
                .Font.SetFontSize(13);
            //
            //row 3
            ws.Cell(3, 1).Value = $"{requiredTranslates.Where(a => a.Key.Equals("Report Create Date")).Select(a => a.Value).SingleOrDefault() ?? "Report Create Date"}: {DateTime.Now:yyyy/MM/dd - HH:mm}";
            var rngTable3 = ws.Range(ws.Cell(3, 1), ws.Cell(3, columns.Count));
            rngTable3.FirstRow().Merge();

            rngTable3.FirstRow().Style
                .Font.SetItalic()
                .Font.SetUnderline()
                .Font.SetFontSize(13);
            //
            //row 4
            ws.Cell(4, 1).Value = requiredTranslates.Where(a => a.Key.Equals("Report Filters")).Select(a => a.Value).SingleOrDefault() ?? "Report Filters";
            var rngTable4 = ws.Range(ws.Cell(4, 1), ws.Cell(4, columns.Count));
            rngTable4.FirstRow().Merge();

            rngTable4.FirstRow().Style
                .Font.SetBold()
                .Font.SetFontSize(15)
                    .Fill.SetBackgroundColor(XLColor.LightGray);
            //
            //row 5
            string filtersSting = "";
            foreach (var filter in filters)
            {
                string op = filter.FilterOperator switch
                {
                    ReportFilterOperator.Contains => "Contains",
                    ReportFilterOperator.StartsWith => "Starts With",
                    ReportFilterOperator.EndsWith => "Ends With",
                    ReportFilterOperator.Equals => "=",
                    ReportFilterOperator.GreaterThan => ">",
                    ReportFilterOperator.GreaterThanOrEqual => ">=",
                    ReportFilterOperator.LessThan => "<",
                    ReportFilterOperator.LessThanOrEqual => "<=",
                    _ => "Undefined",
                };

                filtersSting += $"{requiredTranslates.Where(a => a.Key.Equals($"{reportTitle}**{filter.FilterColumn}")).Select(a => a.Value).SingleOrDefault() ?? filter.FilterColumn} {op} {filter.Value}";
                if (!filter.Equals(filters.Last()))
                    filtersSting += "; ";
            }

            ws.Cell(5, 1).Value = filtersSting;
            var rngTable5 = ws.Range(ws.Cell(5, 1), ws.Cell(5, columns.Count));
            rngTable5.FirstRow().Merge();

            rngTable5.FirstRow().Style
               .Font.SetItalic()
               .Font.SetUnderline()
               .Font.SetFontSize(13);
            //
            //row 6
            ws.Cell(6, 1).Value = requiredTranslates.Where(a => a.Key.Equals("Report Data")).Select(a => a.Value).SingleOrDefault() ?? "Report Data";
            var rngTable6 = ws.Range(ws.Cell(6, 1), ws.Cell(6, columns.Count));
            rngTable6.FirstRow().Merge();

            rngTable6.FirstRow().Style
                .Font.SetBold()
                .Font.SetFontSize(15)
                    .Fill.SetBackgroundColor(XLColor.LightGray);
            //

            for (int i = 0; i < columns.Count; i++)
                ws.Cell(7, i + 1).Value = columns[i].ColumnName;

            var rngHeaders = ws.Range(ws.Cell(7, 1), ws.Cell(7, columns.Count));
            rngHeaders.Style
                .Font.SetBold()
                .Font.SetFontColor(XLColor.White)
                .Fill.SetBackgroundColor(XLColor.Black)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            rngHeaders.SetAutoFilter();


            for (int i = 0; i < data.Count; i++)
                for (int j = 0; j < columns.Count; j++)
                    if (!skippedIndexList.Contains(j))
                        ws.Cell(i + 8, j + 1).Value = returnedClass.GetProperty(columns[j].ColumnName).GetValue(data[i]);


            ws.Columns().AdjustToContents();
            ws.RangeUsed().Style.Alignment.SetHorizontal(isRtl ? XLAlignmentHorizontalValues.Right : XLAlignmentHorizontalValues.Left);
            ws.PageSetup.PrintAreas.Add(ws.RangeUsed().RangeAddress.FirstAddress, ws.RangeUsed().RangeAddress.LastAddress);

            using var stream = new sys.IO.MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return (sheetData, content);
        }

        private List<PresentationNotifierModel> Validation(CommandType commandType, SystemReport systemReport)
        {
            return new List<PresentationNotifierModel>();
        }
    }
}
