using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.System.SystemHelp
{
    public class SystemHelpCommand : PresentationNotifierCommand
    {
        public long Id { get; protected set; }
        public string Content { get; protected set; }
        public DateTime ValidFrom { get; protected set; }
        public DateTime? ValidTo { get; protected set; }
        public long SystemTranslateId { get; protected set; }
        public string UserId { get; protected set; }
    }
}
