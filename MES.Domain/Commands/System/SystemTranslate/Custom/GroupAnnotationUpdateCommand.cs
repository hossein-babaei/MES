using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemTranslate.Custom
{
    public class GroupAnnotationUpdateCommand : Command
    {
        public string Keyword { get; set; }
        public int LanguageId { get; set; }
    }
}
