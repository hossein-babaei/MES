using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemTranslate.Custom
{
    public class EditMassTranslationCommand : Command
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public string RowId { get; set; }
    }
}
