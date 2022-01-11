namespace MES.Domain.DirectCommands.System.SystemRoute
{
    public class SystemRouteWithFunctionCommand
    {
        public int Id { get; set; }
        public string ActionName { get; set; }
        public string ControllerName { get; set; }
        public string Path { get; set; }
        public string DisplayName { get; set; }
        public string FunctionName { get; set; }
        public string TranslateValue { get; set; }
        public long? LanguageId { get; set; }
    }
}
