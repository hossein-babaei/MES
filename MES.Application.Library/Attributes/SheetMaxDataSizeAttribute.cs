using System;

namespace MES.Application.Library.Attributes
{
    public class SheetMaxDataSizeAttribute : Attribute
    {
        public int Size { get; private set; }

        public SheetMaxDataSizeAttribute(int maximumColumnSizeInPixel)
        {
            Size = maximumColumnSizeInPixel;
        }
    }
}
