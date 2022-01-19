namespace MES.Domain.DirectCommands.System.SystemRoute
{
    public class SystemRouteWithFunctionCommand
    {
        public string ActionName { get; set; }
        public string ControllerName { get; set; }
        public string Path { get; set; }
        public string DisplayName { get; set; }
        public long? FunctionId { get; set; }
        public string FunctionName { get; set; }
        public long? SubModuleId { get; set; }
        public string SubModuleName { get; set; }
        public string SubModuleShortName { get; set; }
        public long? ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string ModuleShortName { get; set; }
        public string TranslateValue { get; set; }
        public long? LanguageId { get; set; }
    }
}
