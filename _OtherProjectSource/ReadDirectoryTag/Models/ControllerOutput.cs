namespace ReadDirectoryTag.Models
{
    public class ControllerOutput
    {
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string DisplayName { get; set; }
        public string ModuleName { get; set; }
        public string SubModuleName { get; set; }
        public string SubModuleShortName { get; set; }
        public string FunctionName { get; set; }
        public string ModelName { get; set; }

        public MES.Application.Library.Enums.SystemRouteTypes Type { get; set; }
    }
}
