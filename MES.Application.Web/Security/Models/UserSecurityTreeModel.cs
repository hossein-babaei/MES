using MES.Application.Library.Enums;
using System.Collections.Generic;

namespace MES.Application.Web.Security.Models
{
    public class UserSecurityTreeModel
    {
        public string Controller { get; set; }
        public string Action { get; set; }
        public string Query { get; set; }
        public string Route { get; set; }
        public long RouteId { get; set; }
        public long FunctionId { get; set; }
        public string FunctionName { get; set; }
        public SystemPermissionTypes AccessType { get; set; }
    }

    public class UserSecurityTreeModelModel
    {
        public long FunctionId { get; set; }
        public string FunctionName { get; set; }
        public long ModelId { get; set; }
        public string ModelName { get; set; }
        public SystemPermissionTypes AccessType { get; set; }
        public List<UserSecurityTreeModelPropertyModel> UserSecurityTreeModelPropertyModels { get; set; }
    }

    public class UserSecurityTreeModelPropertyModel
    {
        public long ModelId { get; set; }
        public long ModelPropertyId { get; set; }
        public string PropertyName { get; set; }
        public SystemPermissionTypes AccessType { get; set; }
    }
}
