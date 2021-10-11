using MES.Application.Library.Enums;
using System;

namespace MES.Domain.Commands.System.SystemTranslate
{
    public class DeleteSystemTranslateCommand : SystemTranslateCommand
    {
        public DeleteSystemTranslateCommand()
        {

        }

        public DeleteSystemTranslateCommand(string key, string value, SystemTranslateTypes type, SystemTranslateSystemTypes? systemType, long languageId)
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
