using System;

namespace MES.Domain.Commands.System.SystemHelp
{
    public class EditSystemHelpCommand : SystemHelpCommand
    {
        public EditSystemHelpCommand()
        {
        }

        public EditSystemHelpCommand(long id, string content, DateTime validTo, long systemTranslateId, string userId)
        {
            Id = id;
            Content = content;
            ValidTo = validTo;
            SystemTranslateId = systemTranslateId;
            UserId = userId;
        }
    }
}
