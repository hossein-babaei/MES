using MES.Domain.Enums;
using System;

namespace MES.Attributes
{
    public class ActionTypeAttribute : Attribute
    {
        public ActionTypeAttribute(SystemRouteTypes type)
        {

        }
    }
}
