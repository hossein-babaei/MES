using MES.Application.Library.Enums;
using System;

namespace MES.Application.Library.Attributes
{
    public class SheetCellTextWrapAttribute : Attribute
    {
        public SheetTextWrapEnum TextWrap { get; private set; }

        public SheetCellTextWrapAttribute(SheetTextWrapEnum textWrap)
        {
            TextWrap = textWrap;
        }
    }
}
