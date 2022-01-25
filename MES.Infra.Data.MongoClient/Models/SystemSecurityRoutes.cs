using MES.Application.Library.Enums;

namespace MES.Infra.Data.MongoClient.Models
{
    public class SystemSecurityRoutes
    {
        public long Id { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string QueryString { get; set; }
        public string DisplayName { get; set; }
        public SystemRouteTypes Type { get; set; }
        public long? FunctionId { get; set; }
        public string RowId { get; set; }
        public byte[] RowVersion { get; set; }
    }
}
