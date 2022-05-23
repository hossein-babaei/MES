using MES.Application.Library.Extender;
using MES.Application.Library.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace MES.Application.Web.Services
{
    public class LuckySheetService
    {
        public SheetConfigColumnLengthModel MakeSheetColumnLengthData(List<(int columnIndex, int columnValue)> columnInfo)
        {
            var sheetConfigColumnlenModel = new SheetConfigColumnLengthModel();
            var reflectedSheet = sheetConfigColumnlenModel.GetType();

            var typeExtender = new TypeExtender(reflectedSheet.Name, reflectedSheet);

            foreach (var t in columnInfo)
            {
                List<Tuple<Type, object[]>> a = new() { new Tuple<Type, object[]>(typeof(JsonPropertyAttribute), new object[] { t.columnIndex.ToString() }) };

                typeExtender.AddProperty($"columnlength{t.columnIndex}", typeof(int), attributesWithValues: a);
            }

            var returnedClass = typeExtender.FetchType();
            var obj = Activator.CreateInstance(returnedClass);

            foreach (var t in columnInfo)
                obj.GetType().GetProperty($"columnlength{t.columnIndex}").SetValue(obj, t.columnValue);

            return (SheetConfigColumnLengthModel)obj;
        }

        public string MakeSheetData<Model>(List<Model> data, MakeSheetDataInputModel input) where Model : class
        { 
            Type itemType = typeof(Model);
            string modelName = itemType.Name;
            PropertyInfo[] props = itemType.GetProperties();
            foreach (var d in data)
            {
       
            }
            return "";
        }
    }
}
