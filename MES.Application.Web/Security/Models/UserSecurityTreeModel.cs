using MES.Application.Library.Enums;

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
        public SystemPermissionTypes AccessType { get; set; }
    }
}
