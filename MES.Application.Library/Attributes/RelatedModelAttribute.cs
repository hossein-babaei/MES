using System;

namespace MES.Application.Library.Attributes
{
    public class RelatedModelAttribute : Attribute
    {
        /// <summary>
        /// This attribute used for related model to search models. in global search we can use this property for give access to this search model according to related model
        /// </summary>
        /// <param name="modelName"></param>
        public RelatedModelAttribute(string modelName)
        {

        }
    }
}
