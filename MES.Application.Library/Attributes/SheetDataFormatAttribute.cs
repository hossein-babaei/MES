using MES.Application.Library.Enums;
using System;

namespace MES.Application.Library.Attributes
{
    public class SheetDataFormatAttribute : Attribute
    {
        public SheetDataFormatEnum Format { get; private set; }

        public SheetDataFormatAttribute(SheetDataFormatEnum format)
        {
            Format = format;
        }
    }
}
