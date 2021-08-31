namespace ReadDirectoryTag.Models
{
    public class ControllerOutput
    {
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string DisplayName { get; set; }

        public MES.Domain.Enums.SystemRouteTypes Type { get; set; }
    }
}
