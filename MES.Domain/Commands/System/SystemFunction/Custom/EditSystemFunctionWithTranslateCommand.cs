using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemFunction.Custom
{
    public class EditSystemFunctionWithTranslateCommand : Command
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string TranslatedName { get; set; }
        public bool TranslateNavigationMap { get; set; } = true;
        public string TableName { get; set; }
        public long? TableId { get; set; }
        public long[] Routes { get; set; }
        public string Code { get; set; }
        public int Predecessor { get; set; }
        public long SubModuleId { get; set; }

        public string Culture { get; set; }
    }
}
