using System;

namespace MES.Application.Library.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class IgnorePropertyAttribute : Attribute
    {
        public IgnorePropertyAttribute() { }
    }
}
