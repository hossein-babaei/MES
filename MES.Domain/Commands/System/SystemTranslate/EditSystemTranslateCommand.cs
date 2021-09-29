using MES.Application.Library.Enums;
using System;

namespace MES.Domain.Commands.System.SystemTranslate
{
    public class EditSystemTranslateCommand : SystemTranslateCommand
    {
        public EditSystemTranslateCommand()
        {

        }

        public EditSystemTranslateCommand(string key, string value, SystemTranslateTypes type, SystemTranslateSystemTypes? systemType, long languageId)
        {
            Key = key;
            Value = value;
            Type = type;
            SystemType = systemType;
            LastModifiedDateTime = DateTime.Now;
            LanguageId = languageId;
        }
    }
}
