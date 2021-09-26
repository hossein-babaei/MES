using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES.Domain.Commands.System.SystemLanguage
{
    public class CreateSystemLanguageCommand : SystemLanguageCommand
    {
        public CreateSystemLanguageCommand(string name, string displayName, string nativeName, string languageShortName, string regionShortName, bool isActive, bool isSystemic)
        {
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
