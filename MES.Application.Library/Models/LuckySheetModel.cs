using System.Collections.Generic;

namespace MES.Application.Library.Models
{
#pragma warning disable IDE1006 // Naming Styles
    public class SheetModel
    {
        public string name { get; set; }
        public int index { get; set; }
        public int order { get; set; }
        public int status { get; set; }
        public SheetConfigModel config { get; set; }
        public SheetFrozenConfigModel frozen { get; set; }
        public List<SheetCellDataModel> celldata { get; set; }
        public SheetFilterSelectModel filter_select { get; set; }
    }

    public class SheetFilterSelectModel
    {
        public List<int> row { get; set; }
        public List<int> column { get; set; }
    }

    public class SheetCellDataModel
    {
        public int r { get; set; }
        public int c { get; set; }
        public SheetCellValueModel v { get; set; }
    }

    public class SheetCellValueModel
    {
        //Display value
        public string m { get; set; }
        //Original value
        public string v { get; set; }
        //background color
        public string bg { get; set; }
        //Bold
        public int bl { get; set; } = 0;
        //Text Wrap
        public int tb { get; set; } = 0;
        //formula
        public string f { get; set; }
        public SheetCellFormatModel ct { get; set; }
    }
    public class SheetCellFormatModel
    {
        public string fa { get; set; }
        public string t { get; set; }
    }

    public class SheetFrozenConfigModel
    {
        public string type { get; set; }
        public SheetFrozenRangeConfigModel range { get; set; }
    }

    public class SheetFrozenRangeConfigModel
    {
        public int row_focus { get; set; }
        public int column_focus { get; set; }
    }

    public class SheetConfigModel
    {
        public SheetConfigColumnLengthModel columnlen { get; set; }
    }

    public class SheetConfigColumnLengthModel
    {
    }

#pragma warning restore IDE1006 // Naming Styles

    public class MakeSheetDataInputModel
    {
        public string SheetName { get; set; }
        public int Index { get; set; }
        public int Order { get; set; }
    }
}
