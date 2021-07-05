namespace ReadDirectoryTag.Models
{
    public enum SystemRouteTypes
    {
        Read,
        Delete,
        Create,
        GetUpdate,
        PostUpdate,
        Print,
        Export,
        Email,
        Execute,
        Other
    }

    public class ControllerOutput
    {
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string DisplayName { get; set; }

        public byte Type { get; set; }
    }
}
