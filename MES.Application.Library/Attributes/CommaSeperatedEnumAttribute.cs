using System;

namespace MES.Application.Library.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class CommaSeparatedEnumAttribute : Attribute
    {
        public CommaSeparatedEnumAttribute()
        {

        }
    }
}
