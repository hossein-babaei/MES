using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemFunctionModel
{
    public class SystemFunctionModelCommand : Command
    {
        public long Id { get; set; }
        public int Sequence { get; set; }
        public int LevelNumber { get; set; }
        public long SystemModelId { get; set; }
        public long SystemFunctionId { get; set; }
    }
}
