using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;

namespace MES.Application.DataSheetModels.System
{
    public class SystemTranslateSheetModel
    {
        [SheetMaxDataSize(50)]
        [SheetDataFormat(SheetDataFormatEnum.Integer)]
        public long Id { get; set; }

        [SheetMaxDataSize(250)]
        [SheetDataFormat(SheetDataFormatEnum.String)]
        [SheetCellTextWrap(SheetTextWrapEnum.WordWrap)]
        public string Key { get; set; }

        [SheetMaxDataSize(250)]
        [SheetDataFormat(SheetDataFormatEnum.String)]
        [SheetCellTextWrap(SheetTextWrapEnum.WordWrap)]
        public string Value { get; set; }

        [SheetMaxDataSize(90)]
        [SheetDataFormat(SheetDataFormatEnum.String)]
        public string CreateDateTime { get; set; }

        [SheetMaxDataSize(90)]
        [SheetDataFormat(SheetDataFormatEnum.String)]
        public string LastModifiedDate { get; set; }

        [SheetMaxDataSize(150)]
        [SheetDataFormat(SheetDataFormatEnum.String)]
        public string Type { get; set; }

        [SheetMaxDataSize(100)]
        [SheetDataFormat(SheetDataFormatEnum.String)]
        public string LanguageName { get; set; }
    }
}
