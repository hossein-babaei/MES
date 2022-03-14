using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemTranslate.Custom
{
    public class GroupAnnotationUpdateCommand : Command
    {
        public string IdList { get; set; }
        public string NewTranslate { get; set; }
    }
}
