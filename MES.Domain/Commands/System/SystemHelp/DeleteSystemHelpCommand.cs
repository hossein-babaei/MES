using System;

namespace MES.Domain.Commands.System.SystemHelp
{
    public class DeleteSystemHelpCommand : SystemHelpCommand
    {
        public DeleteSystemHelpCommand()
        {

        }

        public DeleteSystemHelpCommand(long id, string content, DateTime validTo, long systemTranslateId, string userId)
        {
            Id = id;
            Content = content;
            ValidTo = validTo;
            SystemTranslateId = systemTranslateId;
            UserId = userId;
        }
    }
}
