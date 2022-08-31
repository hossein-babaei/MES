using MES.Application.Library.Models;
using System;
using System.Collections.Generic;

namespace MES.Application.Library.LuckySheet
{
    public interface ILuckySheetService
    {
        public string MakeSheetData(Type itemType, List<dynamic> data, MakeSheetDataInputModel input);
        public string MakeSheetData<Model>(List<dynamic> data, MakeSheetDataInputModel input) where Model : class;
    }
}
