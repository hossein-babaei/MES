using MES.Application.Library.Enums;
using System;

namespace MES.Application.Library.Attributes
{
    public class RelationshipAttribute : Attribute
    {
        public RelationshipAttribute(string tableName, string relatedColumn, SystemModelPropertyRelationType type)
        {

        }
    }
}
