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

namespace MES.Infra.Data.Repository.System
{
    public class SystemReportRepository : Repository<SystemReport>, ISystemReportRepository
    {

        private readonly ILuckySheetService _luckySheetService;
        private readonly IWhereClauseBuilderService _whereClauseBuilderService;

        public SystemReportRepository(DbFactory dbFactory, ILuckySheetService luckySheetService, IWhereClauseBuilderService whereClauseBuilderService) : base(dbFactory)
        {
            _validation = Validation;
            _luckySheetService = luckySheetService;
            _whereClauseBuilderService = whereClauseBuilderService;
        }

        public (string SheetData, byte[] SheetBytes) ProcessViewerDatasheetPostRequest(string connectionString, string queryString, string reportTitle, List<MakeWhereInputModel> whereCluaseList)
        {
            var whereCluase = _whereClauseBuilderService.MakeWhereCondition(whereCluaseList);

            SqlDataAccess sqlDataAccess = new(connectionString);
            var columns = sqlDataAccess.GetTableColumns(queryString);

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

            var sql = new SqlDataAccess(connectionString);
            var dataReader = sql.GetDataReader($"{queryString} Where {whereCluase}", null, sys.Data.CommandType.Text);

            while (dataReader.Read())
            {
                var obj = sys.Activator.CreateInstance(returnedClass);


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
            ws.RightToLeft = CultureInfo.CurrentCulture.TextInfo.IsRightToLeft;

            ws.Cell(1, 1).Value = docTitle;

            for (int i = 0; i < columns.Count; i++)
                ws.Cell(2, i + 1).Value = columns[i].ColumnName;


            var rngTable = ws.Range(ws.Cell(1, 1), ws.Cell(2, columns.Count));
            rngTable.FirstRow().Merge();

            rngTable.FirstRow().Style
                .Font.SetBold()
                .Font.SetFontSize(15)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            var rngHeaders = rngTable.Range(rngTable.Cell(2, 1), rngTable.Cell(2, columns.Count)); // The address is relative to rngTable (NOT the worksheet)
            rngHeaders.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            rngHeaders.Style.Font.Bold = true;
            rngHeaders.Style.Font.FontColor = XLColor.Black;


            for (int i = 0; i < data.Count; i++)
                for (int j = 0; j < columns.Count; j++)
                    if (!skippedIndexList.Contains(j))
                        ws.Cell(i + 3, j + 1).Value = returnedClass.GetProperty(columns[j].ColumnName).GetValue(data[i]);


            ws.Columns().AdjustToContents();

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
