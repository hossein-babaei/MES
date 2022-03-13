using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemTranslate.Custom
{
    public class CreateSystemTranslateForNewLanguageCommand : Command
    {
        public long LanguageId { get; set; }
    }
}
