using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemEnum
{
    public class SystemEnumCommand : Command
    {
        public long Id { get; set; }
        public string Name { get; set; }
    }
}
