using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemColumn
{
    public class SystemColumnCommand : Command
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public byte Type { get; set; }
        public bool IsDbRequired { get; set; }
        public int Length { get; set; }
        public long SystemFunctionId { get; set; }
    }
}
