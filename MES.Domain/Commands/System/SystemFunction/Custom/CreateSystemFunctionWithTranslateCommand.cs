namespace MES.Domain.Commands.System.SystemFunction.Custom
{
    public class CreateSystemFunctionWithTranslateCommand : CreateSystemFunctionCommand
    {
        public long[] Routes { get; set; }
        public string TranslatedName { get; set; }
        public string CurrentCultureName { get; set; }
        public bool TranslateNavigationMap { get; set; }
    }
}
