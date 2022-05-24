using MES.Application.Library.Models;
using System.Collections.Generic;

namespace MES.Application.Web.Interfaces
{
    public interface ILuckySheetService
    {
        public SheetConfigColumnLengthModel MakeSheetColumnLengthData(List<(int columnIndex, int columnValue)> columnInfo);
        public string MakeSheetData<Model>(List<Model> data, MakeSheetDataInputModel input) where Model : class;
    }
}
