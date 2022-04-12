using System;

namespace MES.Application.Library.Attributes
{
    public class ActionFunctionAttribute : Attribute
    {
        public ActionFunctionAttribute(string FunctionName)
        {

        }
        
        public ActionFunctionAttribute(string FunctionName, string ModelName)
        {

        }
    }
}
