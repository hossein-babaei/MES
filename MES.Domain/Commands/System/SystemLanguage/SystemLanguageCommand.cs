using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemLanguage
{
    public class SystemLanguageCommand : PresentationNotifierCommand
    {
        public long Id { get; set; }
        public string Name { get; protected set; }
        public string DisplayName { get; protected set; }
        public string NativeName { get; protected set; }
        public string LanguageShortName { get; protected set; }
        public string RegionShortName { get; protected set; }
        public bool IsActive { get; protected set; }
        public bool IsSystemic { get; protected set; }
    }
}
