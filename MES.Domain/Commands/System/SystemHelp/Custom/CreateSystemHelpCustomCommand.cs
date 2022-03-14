using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.System.SystemHelp.Custom
{
    public class CreateSystemHelpCustomCommand : Command
    {
        public long Id { get; set; }
        public string Content { get; set; }
        public DateTime ValidFrom { get; set; } = DateTime.Now;
        public DateTime? ValidTo { get; set; }
        public long SystemTranslateId { get; set; }
        public string UserId { get; set; }
    }
}
