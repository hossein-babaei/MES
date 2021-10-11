using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemEnumValue
{
    public class SystemEnumValueCommand : Command
    {
        public long Id { get; set; }
        public string EnumValName { get; set; }
        public int EnumValValue { get; set; }
        public long EnumId { get; set; }
    }
}
