namespace MES.Domain.Commands.System.SystemLanguage
{
    public class CreateSystemLanguageCommand : SystemLanguageCommand
    {
        public CreateSystemLanguageCommand()
        {

        }

        public CreateSystemLanguageCommand(string name, string displayName, string nativeName, string languageShortName, string regionShortName, bool isActive, bool isSystemic)
        {
            Id = 0;
            Name = name;
            DisplayName = displayName;
            NativeName = nativeName;
            LanguageShortName = languageShortName;
            RegionShortName = regionShortName;
            IsActive = isActive;
            IsSystemic = isSystemic;
        }
    }
}
