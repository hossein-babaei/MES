using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.System.SystemModule
{
    public class SystemModuleCommand : Command
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Code { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
    }
}
