using MES.Application.Library.Enums;
using System;

namespace MES.Domain.Commands.System.SystemTranslate
{
    public class CreateSystemTranslateCommand : SystemTranslateCommand
    {
        public CreateSystemTranslateCommand()
        {

        }
        public CreateSystemTranslateCommand(string key, string value, SystemTranslateTypes type, SystemTranslateSystemTypes? systemType, long languageId)
        {
            Key = key;
            Value = value;
            Type = type;
            SystemType = systemType;
            CreateDateTime = DateTime.Now;
            LastModifiedDateTime = DateTime.Now;
            LanguageId = languageId;
        }
    }
}
