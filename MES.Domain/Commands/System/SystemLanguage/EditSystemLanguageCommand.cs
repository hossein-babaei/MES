namespace MES.Domain.Commands.System.SystemLanguage
{
    public class EditSystemLanguageCommand : SystemLanguageCommand
    {
        public EditSystemLanguageCommand()
        {

        }

        public EditSystemLanguageCommand(long id, string name, string displayName, string nativeName, string languageShortName, string regionShortName, bool isActive, bool isSystemic)
        {
            Id = id;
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
