using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Application.Library.Extender;
using MES.Application.Library.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace MES.Application.Library.LuckySheet
{
    public class LuckySheetService : ILuckySheetService
    {
        public string MakeSheetData(Type itemType, List<dynamic> data, MakeSheetDataInputModel input)
        {
            var dataModel = MakeSheetDataModel(itemType, data, input);
            return $"[{JsonConvert.SerializeObject(dataModel).Replace("@type", "type")}]";
        }

        public string MakeSheetData<Model>(List<dynamic> data, MakeSheetDataInputModel input) where Model : class
        {
            Type itemType = typeof(Model);
            var dataModel = MakeSheetDataModel(itemType, data, input);
            return $"[{JsonConvert.SerializeObject(dataModel).Replace("@type", "type")}]";
        }

        private SheetModel MakeSheetDataModel(Type type, List<dynamic> data, MakeSheetDataInputModel input)
        {
            PropertyInfo[] props = type.GetProperties();
            int propCount = props.Length;
            int[] maximumColumnLength = new int[propCount];
            int[] minimumColumnLength = new int[propCount];
            int[] dataColumnLength = new int[propCount];
            int[] textWraps = new int[propCount];
            SheetDataFormatEnum[] formats = new SheetDataFormatEnum[propCount];

            var dataModel = new SheetModel
            {
                index = input.Index,
                order = input.Order,
                status = 1,
                name = input.SheetName,
                filter_select = new SheetFilterSelectModel
                {
                    column = new List<int> { 0, propCount - 1 },
                    row = new List<int> { 0, data.Count }
                },
                frozen = new SheetFrozenConfigModel
                {
                    type = "rangeRow",
                    range = new SheetFrozenRangeConfigModel { row_focus = 0, column_focus = propCount - 1 }
                },
                config = new SheetConfigModel(),
                celldata = new List<SheetCellDataModel>()
            };

            for (int i = 0; i < propCount; i++)
            {
                foreach (var attr in props[i].GetCustomAttributes(true))
                {
                    textWraps[i] = -1;
                    if (attr is SheetMaxDataSizeAttribute)
                    {
                        SheetMaxDataSizeAttribute dataSize = attr as SheetMaxDataSizeAttribute;
                        maximumColumnLength[i] = dataSize.Size;
                    }
                    else if (attr is SheetDataFormatAttribute)
                    {
                        SheetDataFormatAttribute dataFormat = attr as SheetDataFormatAttribute;
                        formats[i] = dataFormat.Format;
                    }
                    else if (attr is SheetCellTextWrapAttribute)
                    {
                        SheetCellTextWrapAttribute textWrap = attr as SheetCellTextWrapAttribute;
                        textWraps[i] = (int)textWrap.TextWrap;
                    }
                }
                dataModel.celldata.Add(new SheetCellDataModel
                {
                    c = i,
                    r = 0,
                    v = new SheetCellValueModel
                    {
                        v = props[i].Name,
                        m = props[i].Name,
                        bg = "#ccc",
                        bl = 1,
                        ct = new SheetCellFormatModel
                        {
                            fa = "General",
                            t = "g"
                        }
                    }
                });
                minimumColumnLength[i] = CalculateColumnLengthInPixel(props[i].Name);
            }

            foreach (var item in data)
            {
                int itemIndex = data.IndexOf(item);
                var properties = item.GetType().GetProperties();
                for (int i = 0; i < properties.Length; i++)
                {
                    var cellFormat = formats[i];
                    int cellMaxWidth = maximumColumnLength[i];
                    int cellMinWidth = minimumColumnLength[i];
                    SheetCellFormatModel ct = new();

                    switch (cellFormat)
                    {
                        case SheetDataFormatEnum.String:
                            ct.fa = "@";
                            ct.t = "s";
                            break;
                        case SheetDataFormatEnum.Integer:
                            ct.fa = "0";
                            ct.t = "n";
                            break;
                        case SheetDataFormatEnum.Number:
                            ct.fa = "#,##0.00_);(#,##0.00)";
                            ct.t = "n";
                            break;
                        default:
                            ct.fa = "General";
                            ct.t = "g";
                            break;
                    }

                    var itemVal = properties[i].GetValue(item);
                    string itemValue = itemVal is null ? "" : itemVal.ToString();

                    int itemLengthInPixel = CalculateColumnLengthInPixel(itemValue);

                    if (dataColumnLength[i] != cellMaxWidth)
                    {
                        if (itemLengthInPixel < cellMaxWidth)
                            dataColumnLength[i] = itemLengthInPixel;
                        else
                            dataColumnLength[i] = cellMaxWidth;
                    }

                    if (dataColumnLength[i] < cellMinWidth)
                        dataColumnLength[i] = cellMinWidth;

                    var cellData = new SheetCellDataModel
                    {
                        c = i,
                        r = itemIndex + 1,
                        v = new SheetCellValueModel
                        {
                            v = itemValue,
                            m = itemValue,
                            ct = ct
                        }
                    };

                    if (textWraps[i] > -1)
                        cellData.v.tb = textWraps[i];

                    dataModel.celldata.Add(cellData);
                }
            }

            var colIndexValueList = new List<(int columnIndex, int columnValue)>();
            for (int i = 0; i < propCount; i++)
                colIndexValueList.Add(new(i, dataColumnLength[i]));

            dataModel.config = new SheetConfigModel
            {
                columnlen = MakeSheetColumnLengthData(colIndexValueList)
            };
            return dataModel;
        }

        private int CalculateColumnLengthInPixel(string value)
        {
            int averageCharLengthInPixel = 8;
            int length = value.Length;
            return length * averageCharLengthInPixel;
        }

        private SheetConfigColumnLengthModel MakeSheetColumnLengthData(List<(int columnIndex, int columnValue)> columnInfo)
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
    }
}
